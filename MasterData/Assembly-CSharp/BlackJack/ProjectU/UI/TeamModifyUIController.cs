using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamModifyUIController : UIControllerBase
{
	private enum EToggleIndex
	{
		All,
		Friend,
		Invite
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Targets/TargetGroup/PlayerListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelGroupRoot;

	[AutoBind("./Detail/Targets/TargetRankGroup/PlayerListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelGroupItemRoot;

	[AutoBind("./Detail/Targets/TeammateRankGroup/PlayerListScrollViewMin", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rangeMinRoot;

	[AutoBind("./Detail/Targets/TeammateRankGroup/PlayerListScrollViewMax", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rangeMaxRoot;

	[AutoBind("./Detail/JurisdictionGroup/EveryOne", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_allToggle;

	[AutoBind("./Detail/JurisdictionGroup/Friend", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_friendToggle;

	[AutoBind("./Detail/JurisdictionGroup/Invitation", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_inviteToggle;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Detail/ButtonState", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_comfirmBtn;

	public Action actionOnCloseEnd;

	public Action<TeamModifyContext> actionOnConfirm;

	private TeamModifyScrollUIController m_levelGroupCtrl;

	private TeamModifyScrollUIController m_levelGroupItemCtrl;

	private TeamModifyScrollUIController m_rangeMinCtrl;

	private TeamModifyScrollUIController m_rangeMaxCtrl;

	private List<string> m_groupStrList = new List<string>();

	private List<string> m_itemStrList = new List<string>();

	private List<string> m_levelStrList = new List<string>();

	private List<UnchartedGroupInfo> m_groupInfoList = new List<UnchartedGroupInfo>();

	private List<UnchartedGroupItemInfo> m_groupItemInfoList = new List<UnchartedGroupItemInfo>();

	private UnchartedGroupInfo m_selectedGroupInfo;

	private UnchartedGroupItemInfo m_selectedGroupItemInfo;

	private UIToggleGroup m_rightToggleGroup = new UIToggleGroup();

	private int m_selectedMinLevel;

	private int m_selectedMaxLevel;

	private EToggleIndex m_selectedToggleIndex;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_comfirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_levelGroupCtrl = GameObjectUtility.AddControllerToGameObject<TeamModifyScrollUIController>(m_levelGroupRoot);
		m_levelGroupCtrl.actionOnIndexChanged = OnGroupIndexChanged;
		m_levelGroupItemCtrl = GameObjectUtility.AddControllerToGameObject<TeamModifyScrollUIController>(m_levelGroupItemRoot);
		m_levelGroupItemCtrl.actionOnIndexChanged = OnGroupItemIndexChanged;
		m_rangeMinCtrl = GameObjectUtility.AddControllerToGameObject<TeamModifyScrollUIController>(m_rangeMinRoot);
		m_rangeMinCtrl.actionOnIndexChanged = OnRangeMinIndexChanged;
		m_rangeMaxCtrl = GameObjectUtility.AddControllerToGameObject<TeamModifyScrollUIController>(m_rangeMaxRoot);
		m_rangeMaxCtrl.actionOnIndexChanged = OnRangeMaxIndexChanged;
		for (int i = LevelExpUtility.minPlayerLevel; i <= LevelExpUtility.maxPlayerLevel; i++)
		{
			m_levelStrList.Add(i.ToString());
		}
		m_rangeMinCtrl.UpdateView(m_levelStrList);
		m_rangeMaxCtrl.UpdateView(m_levelStrList);
		m_rangeMaxCtrl.SnapLast(p1: false);
		m_allToggle.Initlize();
		m_friendToggle.Initlize();
		m_inviteToggle.Initlize();
		m_rightToggleGroup.actionOnSelectionChanged = OnSelectionChanged;
		m_rightToggleGroup.UpdateToggleList(new CommonStateToggleUIController[3] { m_allToggle, m_friendToggle, m_inviteToggle });
	}

	public void UpdateView(UnchartedGroupInfo p1, UnchartedGroupItemInfo p2)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_groupInfoList.Clear();
		Singleton<UnchartedManager>.Instance.UpdateAllState();
		foreach (KeyValuePair<int, List<UnchartedGroupInfo>> item in Singleton<UnchartedManager>.Instance.GetGroupMapEnumerator())
		{
			foreach (UnchartedGroupInfo item2 in item.Value)
			{
				if (item2.canTeamWork && item2.isOpened)
				{
					m_groupInfoList.Add(item2);
				}
			}
		}
		int num = m_groupInfoList.IndexOf(p1);
		if (num < 0)
		{
			num = 0;
		}
		foreach (UnchartedGroupInfo groupInfo in m_groupInfoList)
		{
			m_groupStrList.Add(groupInfo.name);
		}
		m_levelGroupCtrl.UpdateView(m_groupStrList);
		m_levelGroupCtrl.Snap(num, p2: false);
		m_groupStrList.Clear();
		m_rightToggleGroup.Select(0, p2: true);
		int num2 = m_groupItemInfoList.IndexOf(p2);
		if (num2 < 0)
		{
			num2 = 0;
		}
		m_levelGroupItemCtrl.Snap(num2, p2: true);
	}

	private void OnCloseBtnClicked()
	{
		HandleClose();
	}

	private void OnConfirmBtnClicked()
	{
		HandleClose();
		TeamModifyContext obj = new TeamModifyContext
		{
			groupInfo = m_selectedGroupInfo,
			groupItemInfo = m_selectedGroupItemInfo,
			minLevel = Mathf.Min(m_selectedMinLevel, m_selectedMaxLevel),
			maxLevel = Mathf.Max(m_selectedMinLevel, m_selectedMaxLevel)
		};
		switch (m_selectedToggleIndex)
		{
		case EToggleIndex.All:
			obj.teamAuthority = TeamAuthority.AllPublic;
			break;
		case EToggleIndex.Friend:
			obj.teamAuthority = TeamAuthority.FriendAndGuild;
			break;
		case EToggleIndex.Invite:
			obj.teamAuthority = TeamAuthority.NonPublic;
			break;
		}
		if (actionOnConfirm != null)
		{
			actionOnConfirm(obj);
		}
	}

	private void OnGroupIndexChanged(int p1)
	{
		m_selectedGroupInfo = m_groupInfoList.GetValueSafely(p1);
		m_groupItemInfoList.Clear();
		foreach (UnchartedGroupItemInfo itemInfo in m_selectedGroupInfo.itemInfoList)
		{
			if (itemInfo.isUnlocked && itemInfo.isOpened)
			{
				m_groupItemInfoList.Add(itemInfo);
			}
		}
		foreach (UnchartedGroupItemInfo groupItemInfo in m_groupItemInfoList)
		{
			m_itemStrList.Add(groupItemInfo.level.ToString());
		}
		m_levelGroupItemCtrl.UpdateView(m_itemStrList);
		m_levelGroupItemCtrl.SnapFirst(p1: true);
		m_itemStrList.Clear();
	}

	private void OnGroupItemIndexChanged(int p1)
	{
		m_selectedGroupItemInfo = null;
		if (m_selectedGroupInfo != null)
		{
			m_selectedGroupItemInfo = m_selectedGroupInfo.itemInfoList.GetValueSafely(p1);
		}
	}

	private void OnRangeMinIndexChanged(int p1)
	{
		m_selectedMinLevel = p1 + LevelExpUtility.minPlayerLevel;
	}

	private void OnRangeMaxIndexChanged(int p1)
	{
		m_selectedMaxLevel = p1 + LevelExpUtility.minPlayerLevel;
	}

	private void OnSelectionChanged(int p1)
	{
		m_selectedToggleIndex = (EToggleIndex)p1;
	}

	private void HandleClose()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}
}
