using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupMainViewData
{
	public int EntryId;

	public int CurrentDifficulty;

	public int ProsperityLevel;

	public string ActivityTimeText;

	public bool HasAnyFinishedLevel;

	public ConfigDataWuDaoCupEntryInfo EntryConfig;

	public readonly List<WuDaoCupSectItemData> SectItems = new List<WuDaoCupSectItemData>();

	public WuDaoCupSectItemData ChallengeItem;
}
