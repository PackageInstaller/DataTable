using System;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

[Serializable]
public class BattleEnemyItem
{
	public int guid;

	public int enemyPackId;

	public int enemyId;

	public int lv;

	public int waveId;

	public int subWaveId;

	public BattleSetPosInfo setPosInfo;
}
