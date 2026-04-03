using System;
using System.Collections.Generic;
using System.Text;

namespace wer
{
    public interface IPlayerAttackStrategy
    {
        int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp);
    }
}
