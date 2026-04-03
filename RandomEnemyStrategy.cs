using System;
using System.Collections.Generic;
using System.Text;

namespace wer
{
    public class RandomEnemyStrategy : IEnemyAttackStrategy
    {
        private readonly Random _random = new Random(12345);
        private readonly int[] _damages = { 10, 12, 14 };

        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            int index = _random.Next(0, _damages.Length);
            return _damages[index];
        }
    }
}
