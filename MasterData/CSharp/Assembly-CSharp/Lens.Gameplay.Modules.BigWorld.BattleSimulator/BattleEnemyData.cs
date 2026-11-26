using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

[Serializable]
public class BattleEnemyData
{
	public int curGuid;

	public Dictionary<int, BattleEnemyItem> enemyDic = new Dictionary<int, BattleEnemyItem>();

	public Dictionary<int, Dictionary<int, Dictionary<int, BattleEnemyItem>>> enemyDicByWave = new Dictionary<int, Dictionary<int, Dictionary<int, BattleEnemyItem>>>();
}
