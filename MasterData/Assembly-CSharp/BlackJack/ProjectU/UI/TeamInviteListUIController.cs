using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamInviteListUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./InvitaGroup/PlayerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./BGImages/ToggleLightGroup/FriendImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_friendToggleObj;

	[AutoBind("./BGImages/ToggleLightGroup/GovenImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_guildToggleObj;

	[AutoBind("./InvitaGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_invitaGroup;

	public Action actionOnCloseEnd;

	public Action<TeamInviteListItemUIController> actionOnInviteBtnClicked;

	public Action<ETeamInviteType> actionOnTabItemChanged;

	private TeamInviteListTabItemUIController m_friendTabCtrl;

	private TeamInviteListTabItemUIController m_guildTabCtrl;

	private UIToggleGroup m_toggleGroup = new UIToggleGroup();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(OnItemInit);
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_friendTabCtrl = GameObjectUtility.AddControllerToGameObject<TeamInviteListTabItemUIController>(m_friendToggleObj);
		m_guildTabCtrl = GameObjectUtility.AddControllerToGameObject<TeamInviteListTabItemGuildUIController>(m_guildToggleObj);
		m_toggleGroup.AddToggle(m_friendTabCtrl);
		m_toggleGroup.AddToggle(m_guildTabCtrl);
		m_toggleGroup.actionOnSelectionChanged = OnSelectionChanged;
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		TeamInviteListItemUIController teamInviteListItemUIController = GameObjectUtility.AddControllerToGameObject<TeamInviteListItemUIController>(_1.obj);
		teamInviteListItemUIController.actionOnInviteBtnClicked = OnInviteBtnClicked;
		_1.AddComponent(teamInviteListItemUIController);
	}

	public void UpdateView()
	{
		m_toggleGroup.Select(0, _1: true);
		m_friendTabCtrl.UpdateView();
		m_guildTabCtrl.UpdateView();
	}

	public void UpdateView(List<TeamFriendContext> _1, List<string> _1)
	{
		m_pool.ReleaseAll();
		foreach (TeamFriendContext item in _1)
		{
			TeamInviteListItemUIController teamInviteListItemUIController = m_pool.FetchComponent<TeamInviteListItemUIController>();
			teamInviteListItemUIController.UpdateView(item);
			teamInviteListItemUIController.SetIncitedState(_1.Contains(teamInviteListItemUIController.context.playerId));
		}
		m_invitaGroup.SetToUIStateExtra((_1.Count > 0) ? "Normal" : "None");
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	private void OnSelectionChanged(int _1)
	{
		if (actionOnTabItemChanged != null)
		{
			actionOnTabItemChanged((ETeamInviteType)_1);
		}
	}

	private void OnCloseBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}

	private void OnInviteBtnClicked(TeamInviteListItemUIController _1)
	{
		if (actionOnInviteBtnClicked != null)
		{
			actionOnInviteBtnClicked(_1);
		}
	}
}
