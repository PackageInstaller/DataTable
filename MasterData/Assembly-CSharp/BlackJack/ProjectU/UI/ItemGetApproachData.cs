using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ItemGetApproachData
{
	private int itemId;

	private ItemType itemType;

	private int needCount;

	public int NeedItemId => itemId;

	public int NeedCount
	{
		get
		{
			if (needCount > 0)
			{
				return needCount;
			}
			return 1;
		}
	}

	public ItemType NeedItemType => itemType;

	public ItemGetApproachData(int _1, ItemType _1, int _1)
	{
		itemId = _1;
		itemType = _1;
		needCount = _1;
	}

	public int bagCount()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024Qtd(itemId, itemType);
		}
		return 0;
	}
}
