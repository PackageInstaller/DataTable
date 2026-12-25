using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupRewardRowData
{
	public ConfigDataWuDaoCupProsperityInfo ProsperityConfig;

	public readonly List<WuDaoCupRewardSlotData> RewardSlots = new List<WuDaoCupRewardSlotData>();
}
