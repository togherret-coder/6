using System;
using System.Collections.Generic;
using System.Text;

namespace wer
{
    public class Game
    {
        private const int MaxPlayerHp = 100;
        private const int PlayerStrength = 5;
        private const int LightDamageConst = 10;
        private const int HeavyBase = 12;
        private const int HeavyStep = 2;

        private int _playerHp;
        private int _enemyHp;
        private int _round;
        private IEnemyAttackStrategy _enemyStrategy;
        private bool _enemyHpLessThan25Triggered;
        private bool _enemyHpLessThan50Triggered;

        private readonly LightPlayerAttackStrategy _lightPlayerStrategy = new LightPlayerAttackStrategy();
        private readonly HeavyPlayerAttackStrategy _heavyPlayerStrategy;
        private readonly PlayerDamagePipeline _pipeline;

        public Game()
        {
            _playerHp = MaxPlayerHp;
            _enemyHp = MaxPlayerHp;
            _round = 1;
            _enemyStrategy = new AggressiveEnemyStrategy();
            _enemyHpLessThan25Triggered = false;
            _enemyHpLessThan50Triggered = false;
            _heavyPlayerStrategy = new HeavyPlayerAttackStrategy(HeavyBase, PlayerStrength, HeavyStep);
            _pipeline = new PlayerDamagePipeline();

            // Подписка модификаторов (уровень 2)
            _pipeline.Modifiers += PlayerDamagePipeline.ApplyBonusIfEnemyLow;
            _pipeline.Modifiers += PlayerDamagePipeline.ApplyPenaltyIfPlayerLow;
        }

        private string GetEnemyStrategyName()
        {
            if (_enemyStrategy is AggressiveEnemyStrategy) return "Aggressive";
            if (_enemyStrategy is CarefulEnemyStrategy) return "Careful";
            if (_enemyStrategy is RandomEnemyStrategy) return "Random";
            return "Unknown";
        }

        private void ShowState()
        {
            Console.WriteLine($"Игрок: {_playerHp} HP | Противник: {_enemyHp} HP | Сила: {PlayerStrength} | Раунд: {_round} | Стратегия: {GetEnemyStrategyName()}");
        }

        private void ShowMenu()
        {
            Console.WriteLine($"--- Раунд {_round} | Игрок {_playerHp} HP | Сила {PlayerStrength} | Противник {_enemyHp} HP | Стратегия: {GetEnemyStrategyName()} ---");
            Console.WriteLine("1 - Лёгкий удар");
            Console.WriteLine("2 - Тяжёлый удар");
            Console.WriteLine("3 - Отдых");
            Console.WriteLine("4 - Показать состояние");
            Console.WriteLine("0 - Выход");
        }

        private void UpdateEnemyStrategy()
        {
            if (!_enemyHpLessThan25Triggered && _enemyHp < 25)
            {
                _enemyStrategy = new RandomEnemyStrategy();
                _enemyHpLessThan25Triggered = true;
            }
            else if (!_enemyHpLessThan50Triggered && !_enemyHpLessThan25Triggered && _enemyHp < 50)
            {
                _enemyStrategy = new CarefulEnemyStrategy();
                _enemyHpLessThan50Triggered = true;
            }
        }

        private void ApplyPlayerDamage(int choice)
        {
            int damage;
            string attackType;

            if (choice == 1)
            {
                damage = _lightPlayerStrategy.GetPlayerDamage(_round, _playerHp, _enemyHp);
                attackType = "лёгкий удар (10)";
            }
            else
            {
                damage = _heavyPlayerStrategy.GetPlayerDamage(_round, _playerHp, _enemyHp);
                attackType = $"тяжёлый удар (база {HeavyBase} + Сила×{HeavyStep} = {damage})";
            }

            int originalDamage = damage;
            var context = new DamageContext(_round, _enemyHp, _playerHp, PlayerStrength);
            _pipeline.Apply(ref damage, context);

            Console.WriteLine($"Игрок наносит {attackType}.");

            if (damage != originalDamage)
                Console.WriteLine($"  Урон изменён модификаторами: {originalDamage} → {damage}");

            _enemyHp -= damage;
            if (_enemyHp < 0) _enemyHp = 0;
        }

        private void ApplyRest()
        {
            _playerHp += 5;
            if (_playerHp > MaxPlayerHp) _playerHp = MaxPlayerHp;
            Console.WriteLine("Игрок отдыхает и восстанавливает 5 HP.");
        }

        private void EnemyTurn()
        {
            int enemyDamage = _enemyStrategy.GetEnemyDamage(_round, _enemyHp, _playerHp);
            _playerHp -= enemyDamage;
            if (_playerHp < 0) _playerHp = 0;
            Console.WriteLine($"Противник наносит {enemyDamage} урона.");
        }

        public void Start()
        {
            while (true)
            {
                ShowMenu();
                Console.Write("Ваш выбор: ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Неверный ввод");
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("Выход из игры.");
                    break;
                }

                if (choice == 4)
                {
                    ShowState();
                    continue;
                }

                if (choice < 1 || choice > 3)
                {
                    Console.WriteLine("Неверный ввод");
                    continue;
                }

                // Ход игрока
                if (choice == 1 || choice == 2)
                    ApplyPlayerDamage(choice);
                else if (choice == 3)
                    ApplyRest();

                // Проверка победы игрока
                if (_enemyHp <= 0)
                {
                    Console.WriteLine("Игрок победил!");
                    break;
                }
                UpdateEnemyStrategy();
                EnemyTurn();
                if (_playerHp <= 0)
                {
                    Console.WriteLine("Противник победил!");
                    break;
                }

                _round++;
            }
        }
    }
}
