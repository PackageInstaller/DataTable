using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_RewardsGuide : ModuleGameEvent_Base
{
	protected const string LIST_REWARDS_GUIDE = "list_rewardsGuide";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected LGridViewBinderModuleWrap<CellRewardsGuideItem> m_listRewardsGuide;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	private int m_actId;

	private List<RewardsGuideCardData> m_cardDataList = new List<RewardsGuideCardData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRewardsGuide = new LGridViewBinderModuleWrap<CellRewardsGuideItem>("list_rewardsGuide", bind, this);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewardsGuide.Dispose();
	}

	public override void Created()
	{
		m_listRewardsGuide.SetOnAddAction(OnCellAdd);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_onClickHelp.Add = OnClickHelp;
	}

	public override void OnClose()
	{
		m_onClickHelp.Remove = OnClickHelp;
		base.OnClose();
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		RefreshModule();
	}

	private void RefreshModule()
	{
		m_cardDataList.Clear();
		TDGameEventsRewardsGuideTable instance = TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance();
		if (instance == null)
		{
			return;
		}
		foreach (KeyValuePair<int, TDGameEventsRewardsGuide> item2 in instance)
		{
			TDGameEventsRewardsGuide value = item2.Value;
			if (!CheckCondition(value.modulelock))
			{
				bool flag = CheckCondition(value.moduleShow);
				if (flag || value.buttonGray)
				{
					ERewardsGuideCardState eRewardsGuideCardState = (CheckCondition(value.moduleGray) ? ERewardsGuideCardState.Closed : ((!flag) ? ERewardsGuideCardState.Locked : ERewardsGuideCardState.Normal));
					RewardsGuideCardData item = new RewardsGuideCardData
					{
						Id = value.id,
						Name = value.name.value,
						Desc = value.desc.value,
						BannerBg = value.bannerBg,
						Sort = value.sort,
						Type = value.type,
						JumpId = value.jump,
						Timelimit = value.timelimit,
						RewardShow = value.rewardShow,
						State = eRewardsGuideCardState,
						LockTip = ((eRewardsGuideCardState == ERewardsGuideCardState.Locked && !string.IsNullOrEmpty(value.moduleShow)) ? WorldAdapter.GetConditionTipDesc(value.moduleShow, isGroup: true) : string.Empty),
						ActId = value.actId,
						RedDotName = value.redDotName
					};
					m_cardDataList.Add(item);
				}
			}
		}
		m_cardDataList.Sort((RewardsGuideCardData a, RewardsGuideCardData b) =>
		{
			if (a.State != b.State)
			{
				int state = (int)a.State;
				return state.CompareTo((int)b.State);
			}
			return b.Sort.CompareTo(a.Sort);
		});
		m_listRewardsGuide.Count = m_cardDataList.Count;
	}

	private void OnCellAdd(GameObject go, int index, bool isReload, CellRewardsGuideItem cell)
	{
		if (index >= 0 && index < m_cardDataList.Count)
		{
			cell.SetData(m_cardDataList.get_Item(index));
		}
	}

	private void OnClickHelp()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(data == null))
		{
			PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
			pageCommonIntroductionNewParams.groupId = data.help;
			UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
		}
	}

	private bool CheckCondition(string conditionStr)
	{
		if (string.IsNullOrEmpty(conditionStr))
		{
			return false;
		}
		List<List<int>> list = AzurWorld.ConditionMgr.ParseConditionStrGroup(conditionStr);
		if (list == null || list.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(list.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}
}
