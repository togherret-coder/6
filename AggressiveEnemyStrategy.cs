using System;
using System.Collections.Generic;
using System.Text;

namespace wer
{
    public class AggressiveEnemyStrategy : IEnemyAttackStrategy
    {
        private const int Damage = 15;
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            return Damage;
        }
    }
}
