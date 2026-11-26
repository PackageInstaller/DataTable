using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

[Serializable]
public class SerializableBattleEnemyData
{
	public int curGuid;

	public List<BattleEnemyItem> enemyList = new List<BattleEnemyItem>();

	public List<WaveEnemyInfo> waveEnemyList = new List<WaveEnemyInfo>();
}
