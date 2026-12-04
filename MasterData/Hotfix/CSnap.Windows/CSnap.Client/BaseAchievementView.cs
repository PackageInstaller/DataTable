using System.Collections;
using System.Collections.Generic;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BaseAchievementView : AUILoopCell
{
	private MonoComAchievementItem monoData;

	private ProtoObject.Achievement _curData;

	private List<RewardData> _curRewardList;

	private UIScrollView _scroll_reward;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoComAchievementItem>();
		}
		monoData.btnRecive.onClick.AddListener(OnRecieveBtnClick);
		Signals.Get<AchievementStatusChanged>().AddListener(GetAchiReward);
	}

	public override void OnReleaseCell()
	{
		monoData.btnRecive.onClick.RemoveListener(OnRecieveBtnClick);
		Signals.Get<AchievementStatusChanged>().RemoveListener(GetAchiReward);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_curData = (ProtoObject.Achievement)dataList.get_Item(index);
		cfg.common.Achievement achievement = PbConfigManager.GetTables().TbAchievement.Get(_curData.Id);
		if (achievement != null)
		{
			monoData.txtTitle.SetText((ulong)achievement.Name);
			List<ConditionClient> list = new List<ConditionClient>(_curData.Conditions);
			list.Sort(SortCondition);
			UpdateConditionList(list);
			_scroll_reward = monoData.scrollReward;
			GameObject gameObject = _scroll_reward.itemTemplate.GetChild(0).gameObject;
			if (!gameObject.GetComponent<ComItem>())
			{
				gameObject.AddComponent<ComItem>();
			}
			_curRewardList = ModelFacade4Lobby.GetModel<ModelAchievement>().GetRewardList(_curData.Id);
			_scroll_reward.SetUpdateFunc(RefreshRewardItem);
			_scroll_reward.UpdateScrollView(_curRewardList);
			UpdateStatus();
		}
	}

	private void OnRecieveBtnClick()
	{
		cfg.common.Achievement achievement = PbConfigManager.GetTables().TbAchievement.Get(_curData.Id);
		if (achievement != null)
		{
			ModelFacade4Lobby.GetModel<ModelAchievement>().Req_GetAchievementReward(achievement.SystemId, _curData.Id);
		}
	}

	private void UpdateConditionList(List<ConditionClient> conditionList)
	{
		if (conditionList == null || conditionList.Count <= 0)
		{
			return;
		}
		cfg.common.Achievement achievement = PbConfigManager.GetTables().TbAchievement.Get(_curData.Id);
		if (achievement == null)
		{
			return;
		}
		_ = achievement.Condition;
		for (int i = 0; i < conditionList.Count; i++)
		{
			cfg.common.Condition condition = PbConfigManager.GetTables().TbCondition.Get(conditionList.get_Item(i).ConditionId);
			if (condition == null)
			{
				continue;
			}
			for (int j = 0; j < achievement.Condition.Length; j++)
			{
				if (achievement.Condition[j][0] == conditionList.get_Item(i).ConditionId)
				{
					monoData.txtDes.SetText((ulong)condition.Explain, achievement.Condition[j][1]);
					monoData.sliderProgress.value = conditionList.get_Item(i).Value;
				}
			}
		}
	}

	private void RefreshRewardItem(int index, AUILoopCell cell)
	{
		cell.gameObject.GetComponentInChildren<ComItem>().ShowItemView(_curRewardList.get_Item(index), hideName: true);
	}

	private int SortCondition(ConditionClient a, ConditionClient b)
	{
		return a.ConditionId - b.ConditionId;
	}

	private void GetAchiReward(int achiId)
	{
		if (achiId == _curData.Id)
		{
			_curData.Status = 2;
			UpdateStatus();
		}
	}

	private void UpdateStatus()
	{
		monoData.btnRecive.gameObject.SetActive(_curData.Status == 1);
		monoData.transNotComplete.gameObject.SetActive(_curData.Status == 0);
		monoData.transRecived.gameObject.SetActive(_curData.Status == 2);
	}
}
