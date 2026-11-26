using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellRewardList : UIModule
{
	protected const string SCROLL_REWARD = "scrollReward";

	protected const string TXT_REWARD_TITLE = "txt_rewardTitle";

	protected LGridViewBinderModuleWrap<CellHarvestItem> m_scrollReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardTitle;

	protected const string ANIMATION = "animation";

	protected const string ROOT = "root";

	protected const string CONTENT_LAYOUT = "contentLayout";

	protected Animation m_animation;

	protected RectTransform m_root;

	protected LayoutElement m_contentLayout;

	private TimerComponent m_timerComponent;

	private List<CommonItem> m_rewards = new List<CommonItem>();

	private List<CellBasicItemParams> m_rewardItemParams;

	private bool isStart;

	private float _delayTime;

	private Action m_onLastItemShowComplete;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_root = bind.GetComponent<RectTransform>("root");
		m_contentLayout = bind.GetComponent<LayoutElement>("contentLayout");
		m_scrollReward = new LGridViewBinderModuleWrap<CellHarvestItem>("scrollReward", bind, this);
		m_txtRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txt_rewardTitle", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollReward.Dispose();
	}

	public override void Created()
	{
		m_timerComponent = AddComponent<TimerComponent>();
		m_scrollReward.SetOnAddAction(OnAdd_RewardList);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timerComponent.ClearTimer();
		FreeRewardItemParams();
		m_rewardItemParams = null;
	}

	public void SetShow(bool show)
	{
		if (show)
		{
			m_animation.Play("anim_homelevel_harvest_item_show");
		}
		else
		{
			m_animation.Play("anim_homelevel_harvest_item_hide");
		}
	}

	private void OnAdd_RewardList(GameObject src, int index, bool isAn, CellHarvestItem cell)
	{
		if (index < 0 || index >= m_rewardItemParams?.Count)
		{
			return;
		}
		CellBasicItemParams param = m_rewardItemParams.get_Item(index);
		if (isStart)
		{
			cell.SetShow(show: false);
			cell.DelaySetDataContent(param, index, isStart, (float)index * 0.066f + _delayTime);
			if (index == m_rewardItemParams.Count - 1 && m_onLastItemShowComplete != null)
			{
				cell.SetOnShowComplete(m_onLastItemShowComplete);
			}
		}
		else
		{
			cell.SetDataContent(param, index, isStart);
		}
	}

	private void FreeRewardItemParams()
	{
		List<CellBasicItemParams> rewardItemParams = m_rewardItemParams;
		if (rewardItemParams != null && rewardItemParams.Count > 0)
		{
			for (int i = 0; i < m_rewardItemParams.Count; i++)
			{
				ClassManager.Free(m_rewardItemParams.get_Item(i));
			}
			m_rewardItemParams.Clear();
		}
	}

	private void OnItemClicked(CellBasicItemParams obj)
	{
		if (parent is PageHomeReapRewards pageHomeReapRewards)
		{
			pageHomeReapRewards.OnItemClicked(obj);
		}
	}

	public void SetData(List<CommonItem> rewards, WorldMapBuildType type, bool isStart, float delay = 0f)
	{
		this.isStart = isStart;
		_delayTime = delay;
		m_timerComponent.ClearTimer();
		if (rewards == null || rewards.Count == 0)
		{
			FreeRewardItemParams();
			SetShow(show: false);
			return;
		}
		m_txtRewardTitle.Value = HomeConst.BuildingType2Words.get_Item(type);
		m_rewards.Clear();
		for (int i = 0; i < rewards.Count; i++)
		{
			CommonItem commonItem = rewards.get_Item(i);
			if (commonItem.itemNum != 0)
			{
				m_rewards.Add(commonItem);
			}
		}
		FreeRewardItemParams();
		if (m_rewardItemParams == null)
		{
			m_rewardItemParams = new List<CellBasicItemParams>(m_rewards.Count);
		}
		for (int j = 0; j < m_rewards.Count; j++)
		{
			CommonItem commonItem2 = m_rewards.get_Item(j);
			CellBasicItemParams cellBasicItemParams = ClassManager.Get<CellBasicItemParams>();
			cellBasicItemParams.OnReset();
			cellBasicItemParams.itemId = (int)commonItem2.itemId;
			cellBasicItemParams.itemType = (int)commonItem2.itemType;
			cellBasicItemParams.itemNum = (int)commonItem2.itemNum;
			cellBasicItemParams.guid = commonItem2.guid;
			cellBasicItemParams.isExtraGot = commonItem2.src != 0;
			cellBasicItemParams.callback = OnItemClicked;
			m_rewardItemParams.Add(cellBasicItemParams);
		}
		int num = Mathf.CeilToInt((float)m_rewards.Count / 9f);
		m_contentLayout.preferredHeight = 133.12f * (float)num + 11.87f * (float)(num - 1);
		m_root.ForceUpdateRectTransforms();
		m_scrollReward.Count = m_rewards.Count;
	}

	public void SetOnLastItemShowComplete(Action callback)
	{
		m_onLastItemShowComplete = callback;
	}
}
