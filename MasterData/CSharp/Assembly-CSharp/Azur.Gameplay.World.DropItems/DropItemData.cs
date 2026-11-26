using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.DropItems;

public class DropItemData
{
	public ulong guid;

	public int itemId;

	public int itemNum;

	public int moreItemNum;

	public DataConst.ResType itemType;

	public int quality;

	public EDropItemPoolEnum dropItemType;

	public float height;

	public float time;

	public int splitNum;

	public EDropSourceType dropSourceType;

	public EDropSourceToolType dropSourceToolType;

	public int src;

	public bool ignoreRewardUI;
}
