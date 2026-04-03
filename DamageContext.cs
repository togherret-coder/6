using System;
using System.Collections.Generic;
using System.Text;

namespace wer
{
    public class DamageContext
    {
        public int Round { get; }
        public int EnemyHpBeforeAttack { get; }
        public int PlayerHp { get; }
        public int Strength { get; }

        public DamageContext(int round, int enemyHpBeforeAttack, int playerHp, int strength)
        {
            Round = round;
            EnemyHpBeforeAttack = enemyHpBeforeAttack;
            PlayerHp = playerHp;
            Strength = strength;
        }
    }
}
