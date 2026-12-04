using System.Collections;
using System.Collections.Generic;
using CSnap.Gameplay;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityTowerRankDailyRankRewardItem : AUILoopCell
{
	private MonoActivityTowerRankDailyRankRewardItem _monoData;

	protected override void OnInit()
	{
		base.OnInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityTowerRankDailyRankRewardItem>();
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
	}

	public override void UpdateCell(IList dataList, int index, bool playUpdateAnim)
	{
		ActivityRankReward rankReward = dataList.get_Item(index) as ActivityRankReward;
		UpdateRankRewardData(rankReward, index);
	}

	public void UpdateRankRewardData(ActivityRankReward rankReward, int index)
	{
		ModelRank model = ModelFacade4Lobby.GetModel<ModelRank>();
		int curRange = model.m_curRange;
		RankInfo curRankData = model.m_curRankData;
		int count = model.m_curRankActData.actRankRewardData.topRewardList.Count;
		bool isTop = model.m_isTop;
		bool flag = false;
		if (index <= count - 1)
		{
			flag = curRankData.GetSelfRankData().RankIndex == index + 1;
		}
		else if (!isTop && curRange > rankReward.RankFirst / 100 && curRange <= rankReward.RankSecond / 100)
		{
			flag = true;
		}
		UIUtils.SetActive(_monoData.goNormalBg, !flag);
		UIUtils.SetActive(_monoData.goSelectBg, flag);
		if (index <= count - 1)
		{
			LocalizationManager.Instance.TryGetLanguage(8038uL, out var _);
			_monoData.txtRewardRange.SetText(IntToStringCache.ToStringCached(index + 1));
		}
		else
		{
			bool flag2 = rankReward.RankFirst == 0;
			int num = rankReward.RankFirst / 100;
			int num2 = rankReward.RankSecond / 100;
			string value2 = "";
			if (flag2)
			{
				LocalizationManager.Instance.TryGetLanguage(8029uL, out value2);
				_monoData.txtRewardRange.SetText(string.Format(value2, num2));
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage(8030uL, out value2);
				_monoData.txtRewardRange.SetText(string.Format(value2, num, num2));
			}
		}
		_monoData.listRewardList.Clear();
		foreach (KeyValuePair<int, int> item in rankReward.Reward)
		{
			ComItem comItem = _monoData.listRewardList.AddListItem().transform.GetChild(0)?.GetComponent<ComItem>();
			if (comItem != null)
			{
				comItem.ShowItemView(new RewardData((uint)item.Key, item.Value));
			}
		}
	}
}
