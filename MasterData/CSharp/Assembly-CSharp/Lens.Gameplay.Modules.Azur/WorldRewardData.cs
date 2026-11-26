using Azur.Gameplay.Core.Pool;

namespace Lens.Gameplay.Modules.Azur;

public class WorldRewardData : ICacheAble
{
	public int itemId;

	public int itemType;

	public int itemNum;

	public int deadTime;

	public ulong guid;

	public bool collect;

	public uint[] ext;

	public bool cacheFlag { get; set; }

	public void Reset2Cache()
	{
		itemId = 0;
		itemType = 0;
		itemNum = 0;
		deadTime = 0;
		guid = 0uL;
		collect = false;
		ext = null;
	}
}
