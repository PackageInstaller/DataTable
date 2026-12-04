using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class StoreLotteryRewardQualityItem : AUIItemView
{
	private MonoStoreLotteryRewardQualityItem _monoData;

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreLotteryRewardQualityItem>();
		}
	}

	public void SetTitle(ulong txtId)
	{
		BindUI();
		_monoData.txtQualityDesc.SetText(txtId);
	}

	public void SetRewardList(List<LotteryRewardData> rewardList)
	{
		BindUI();
		_monoData.scrollReward.UpdateScrollView(rewardList);
	}
}
