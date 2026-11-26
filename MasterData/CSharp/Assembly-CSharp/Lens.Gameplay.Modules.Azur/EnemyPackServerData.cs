using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyPackServerData : IClass
{
	public int enemyPackId;

	public int overrideGroupCfgId;

	public EnemyDisplaySlot slotData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public uint lv { get; set; }

	public void OnReset()
	{
		enemyPackId = 0;
		overrideGroupCfgId = 0;
		slotData.Reset();
	}
}
