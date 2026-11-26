using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class PagePetCatalogueRewardReceiveOption : UIOptions
{
	public List<PagePetCatalogueSinglePetLvInfo> petLvInfoList = new List<PagePetCatalogueSinglePetLvInfo>();

	public List<RewardData> rewardDataList = new List<RewardData>();

	public override void OnReset()
	{
		petLvInfoList.Clear();
		rewardDataList.Clear();
	}
}
