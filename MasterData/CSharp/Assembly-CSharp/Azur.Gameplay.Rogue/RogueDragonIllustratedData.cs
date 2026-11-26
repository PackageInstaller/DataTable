using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueDragonIllustratedData : IStoreData<RogueDragonData>
{
	public TDRogueDragon cfg;

	public int level = -1;

	public bool HasUnlocked(int level)
	{
		return this.level >= level;
	}

	public bool HasUnlocked()
	{
		return level >= 0;
	}

	public void Populate(RogueDragonData data)
	{
		if (data != null && cfg.id == data.itemId)
		{
			level = (int)data.itemLevel;
		}
	}
}
