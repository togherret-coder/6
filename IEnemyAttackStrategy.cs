using System;
using System.Collections.Generic;
using System.Text;

namespace wer
{
    public interface IEnemyAttackStrategy
    {
        int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp);
    }
}
