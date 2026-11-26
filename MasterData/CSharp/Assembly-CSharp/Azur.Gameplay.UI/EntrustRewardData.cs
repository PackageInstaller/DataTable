using System.Collections.Generic;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class EntrustRewardData : IStoreData<OverStarReward>
{
	public uint star;

	public List<Lens.Gameplay.UI.CommonItem> items = new List<Lens.Gameplay.UI.CommonItem>();

	public void Populate(OverStarReward data)
	{
		star = data.star;
		DataUtil.PopulateStoreDataList(items, data.rewards.rewards);
	}
}
