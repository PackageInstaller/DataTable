using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class FriendUITask(string _1) : UITask(typeof(FriendUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FriendUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FriendPrefab_ABS/FriendUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FriendUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FriendUIController"),
			m_ctrlName = "FriendUIController"
		}
	};

	private FriendUIController m_friendUIController;

	public const string ParamKey_OpenAddFriend = "OpenAddFriend";

	private FriendPanelType m_panelType;

	private List<string> m_invitedRecommendFriendIDList = new List<string>();

	private List<UserSummary> m_recommendFriendList = new List<UserSummary>();

	private List<UserSummary> m_findFriendList = new List<UserSummary>();

	private List<string> m_getFriendshipPointUserIDList = new List<string>();

	private List<string> m_tmpInvitedList = new List<string>();

	private List<UserSummary> m_recentChatPlayerList = new List<UserSummary>();

	private string m_unblockPlayerUserId;

	private string m_kickPlayerUserId;

	private string m_kickPlayerUserName;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FriendUITask StartTask(UIIntent _1, Action _1)
	{
		_ = GameManager.Instance.PlayerContext;
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Friend))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FriendUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FriendUITask result))
		{
			Debug.LogError("start FriendUITask error! ");
			return null;
		}
		return result;
	}

	public static bool IsFriendshipGivingFunctionOpen(bool _1 = false)
	{
		return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FriendshipGiving, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_friendUIController = m_uiCtrlArray[0] as FriendUIController;
		if (m_friendUIController != null)
		{
			m_friendUIController.EventOnReturn += FriendUIController_OnReturn;
			m_friendUIController.EventOnShowPanel += FriendUIController_OnShowPanel;
			m_friendUIController.EventOnShowPlayerSimpleInfo += FriendUIController_OnShowPlayerInfo;
			m_friendUIController.EventOnAddFriend += FriendUIController_OnAddFriend;
			m_friendUIController.EventOnUnblockPlayer += FriendUIController_OnUnblockPlayer;
			m_friendUIController.EventOnChat += FriendUIController_OnChat;
			m_friendUIController.EventOnSendFriendshipPoint += FriendUIController_OnSendFriendshipPoint;
			m_friendUIController.EventOnGetFriendshipPoint += FriendUIController_OnGetFriendshipPoint;
			m_friendUIController.EventOnFinishStateFriendshipPoint += FriendUIController_OnFinishStateFriendshipPoint;
			m_friendUIController.EventOnSendAllFriendshipPoint += FriendUIController_OnSendAllFriendshipPoint;
			m_friendUIController.EventOnGetAllFriendshipPoint += FriendUIController_OnGetAllFriendshipPoint;
			m_friendUIController.EventOnFindFriend += FriendUIController_OnFindFriend;
			m_friendUIController.EventOnGetRecommendFriendsList += FriendUIController_OnGetRecommendFriendList;
			m_friendUIController.EventOnFriendApplyAceept += FriendUIController_OnFriendInviteAceept;
			m_friendUIController.EventOnFriendApplyDecline += FriendUIController_OnFriendInviteDecline;
			m_friendUIController.SetButtonClickListener("m_ExplainButton", FriendUIController_OnClickExplainCb);
			m_friendUIController.SetButtonClickListener("m_ExplainButton", FriendUIController_OnShowHelp);
			m_friendUIController.m_friendHelperCtrl.EventOnAidSetCharacters = OnAidSetCharacters;
		}
		m_playerContext.EventOnFriendGetSocialRelationAck += OnFriendGetSocialRelation;
		m_playerContext.EventOnFriendReceivedReputationNtf += OnFriendReceivedReputationNtf;
	}

	private void OnAidSetCharacters(List<int> _1)
	{
		PlayUIProcess(m_friendUIController.GetFriendHelperCloseProcess());
		FriendAidSetCharactersNetTask friendAidSetCharactersNetTask = new FriendAidSetCharactersNetTask(_1);
		friendAidSetCharactersNetTask.EventOnStop += (Task task) =>
		{
			FriendAidSetCharactersNetTask friendAidSetCharactersNetTask2 = task as FriendAidSetCharactersNetTask;
			if (friendAidSetCharactersNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
			}
			else
			{
				ShowErrorMessage(friendAidSetCharactersNetTask2.Result);
			}
		};
		friendAidSetCharactersNetTask.Start();
	}

	private void OnFriendGetSocialRelation(int _1)
	{
		m_currPipeLineCtx.m_blockGlobalUIInput = false;
		StartUpdatePipeLine(null, true);
	}

	private void OnFriendReceivedReputationNtf(string _1)
	{
		if (State == TaskState.Running)
		{
			Debug.Log($"OnFriendReceivedReputationNtf FriendUITask, giverUserId: {_1}");
			FriendUIController_OnShowPanel(m_panelType);
		}
	}

	private void FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag _1 = FriendSocialRelationFlag.All)
	{
		StartUpdatePipeLine(null, true);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_playerContext.EventOnFriendGetSocialRelationAck -= OnFriendGetSocialRelation;
		m_playerContext.EventOnFriendReceivedReputationNtf -= OnFriendReceivedReputationNtf;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			DelayPlayProcess(m_friendUIController.CreateUIProcess(), 1uL, () =>
			{
				OnGetSocialRelation();
				UpdatePanel();
			});
			m_friendUIController.SetPanelScrollViewReset();
			m_friendUIController.SetFirstToggleOn(m_panelType);
		}
		else
		{
			UpdatePanel();
		}
		m_friendUIController.InitViews(m_playerContext.GamePlayer._0024VRd().Count);
		UpdateRedPoint();
	}

	protected override void PostUpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom && uIIntentCustom.GetStructParam<bool>("OpenAddFriend"))
		{
			uIIntentCustom.SetParam("OpenAddFriend", false);
			m_friendUIController.OnAddFriendButtonClick();
		}
		base.PostUpdateView();
	}

	private void FriendUIController_OnReturn()
	{
		m_panelType = FriendPanelType.Friend;
		CleanCache();
		PlayUIProcess(m_friendUIController.GetFriendHelperCloseProcess(_1: true));
		Pause();
		ReturnPrevUITask();
	}

	private void CleanCache()
	{
		m_recentChatPlayerList.Clear();
		m_tmpInvitedList.Clear();
	}

	private void FriendUIController_OnShowHelp(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Friend);
	}

	public void UpdateRedPoint()
	{
		List<UserSummary> list = m_playerContext.GamePlayer._0024xRd();
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_FRIEND_APPLY, list.Count);
		if (IsFriendshipGivingFunctionOpen())
		{
			bool flag = m_playerContext.GamePlayer._0024jsd(out var _);
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_FRIEND_GIVE_ALL, flag ? 1 : 0);
			bool flag2 = m_playerContext.GamePlayer._0024wOD(out var _);
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_FRIEND_RECEIVE_ALL, flag2 ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_FRIEND_GIVE_ALL, 0);
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_FRIEND_RECEIVE_ALL, 0);
		}
	}

	private void UpdatePanel()
	{
		if (m_panelType == FriendPanelType.Friend)
		{
			m_friendUIController.SetFriendPanel(m_playerContext.GamePlayer._0024VRd());
		}
		else if (m_panelType == FriendPanelType.AcrossServerFriend)
		{
			m_friendUIController.SetAcrossServerFriendPanel(m_playerContext.GamePlayer._0024wRd());
		}
		else if (m_panelType == FriendPanelType.Recent)
		{
			m_friendUIController.SetRecentPanel(m_recentChatPlayerList);
		}
		else
		{
			if (m_panelType == FriendPanelType.Group)
			{
				return;
			}
			if (m_panelType == FriendPanelType.Shield)
			{
				m_friendUIController.SetShieldPanel(m_playerContext.GamePlayer._0024WRd());
			}
			else if (m_panelType == FriendPanelType.AddFriend)
			{
				if (m_friendUIController.m_isFindFriend)
				{
					SetCurrentFindFriendList();
				}
				if (m_friendUIController.m_isRecommendFriend)
				{
					SetCurrentRecommedFriendList();
				}
				m_friendUIController.SetApplyFriendsList(m_playerContext.GamePlayer._0024xRd());
			}
			else if (m_panelType == FriendPanelType.FriendInviteToGroup)
			{
				m_friendUIController.SetInviteFriendToGroupPanel();
			}
			else if (m_panelType == FriendPanelType.FriendHelper)
			{
				m_friendUIController.SetFriendHelperPanel();
			}
		}
	}

	private void FriendUIController_OnShowPanel(FriendPanelType _1)
	{
		bool flag = _1 == FriendPanelType.FriendHelper;
		m_friendUIController.ToggleFriendHelperMode(flag);
		m_panelType = _1;
		switch (m_panelType)
		{
		case FriendPanelType.Friend:
			FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend);
			break;
		case FriendPanelType.AcrossServerFriend:
			FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend);
			break;
		case FriendPanelType.Recent:
			FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend);
			break;
		case FriendPanelType.Group:
			UpdatePanel();
			break;
		case FriendPanelType.Shield:
			FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Block);
			break;
		case FriendPanelType.AddFriend:
			FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend | FriendSocialRelationFlag.Invited);
			break;
		case FriendPanelType.FriendInviteToGroup:
			FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend);
			break;
		case FriendPanelType.FriendHelper:
			m_friendUIController.SetFriendHelperPanel();
			break;
		}
	}

	private void OnShowPlayerSimpleInfo(BusinessCard _1, UserSummary _1, Vector3 _1, PostionType _1)
	{
		PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, _1, _1, m_currIntent);
		if (playerSimpleInfoUITask != null)
		{
			playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
			playerSimpleInfoUITask.EventOnGetSocialRelation += PlayerSimpleInfoUITask_GetSocialRelation;
			playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnGetSocialRelation -= PlayerSimpleInfoUITask_GetSocialRelation;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetSocialRelation()
	{
		FriendUIController_OnGetSocialRelation();
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	private void ShowErrorMessage(int _1)
	{
		m_friendUIController.ShowFriendShipPointTip(ConfigDataUtils._0024lGb(_1));
	}

	private void ShowMessage(string _1)
	{
		m_friendUIController.ShowFriendShipPointTip(_1);
	}

	private void ShowMessageForFriendshipPointSend(int _1)
	{
		if (_1 > 0)
		{
			CommonUITask.Instance.ShowReputationGet(_1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ReceiveReputation), _1));
		}
	}

	private void ShowMessageForFriendshipPointReceive(int _1)
	{
		if (_1 > 0)
		{
			int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendReceiveEnergyValue) * _1;
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BuyEnergyTip4), num));
		}
	}

	private void OnGetSocialRelation(FriendSocialRelationFlag _1 = FriendSocialRelationFlag.All)
	{
		FriendUIController_OnGetUserSummary(m_playerContext.GamePlayer._0024MID(), _1: true, () =>
		{
			GetFriendSocialRelationNetTask getFriendSocialRelationNetTask = new GetFriendSocialRelationNetTask(_1);
			getFriendSocialRelationNetTask.EventOnStop += (Task task) =>
			{
				GetFriendSocialRelationNetTask getFriendSocialRelationNetTask2 = task as GetFriendSocialRelationNetTask;
				if (getFriendSocialRelationNetTask2.Result != 0)
				{
					ShowErrorMessage(getFriendSocialRelationNetTask2.Result);
				}
			};
			getFriendSocialRelationNetTask.Start();
		});
	}

	private void FriendUIController_OnGetUserSummary(List<string> _1, bool _1, Action _1 = null)
	{
		if (_1.Count == 0)
		{
			m_recentChatPlayerList.Clear();
			if (_1 != null)
			{
				_1();
			}
			_1 = null;
			return;
		}
		GetUserSummaryNetTask getUserSummaryNetTask = new GetUserSummaryNetTask(_1);
		getUserSummaryNetTask.EventOnStop += (Task task) =>
		{
			GetUserSummaryNetTask getUserSummaryNetTask2 = task as GetUserSummaryNetTask;
			if (getUserSummaryNetTask2.Result == 0)
			{
				if (_1)
				{
					m_recentChatPlayerList = getUserSummaryNetTask2.m_summaries;
					m_recentChatPlayerList.Sort(FriendUIController_Sort);
				}
				if (_1 != null)
				{
					_1();
				}
				_1 = null;
			}
			else
			{
				ShowErrorMessage(getUserSummaryNetTask2.Result);
			}
		};
		getUserSummaryNetTask.Start();
	}

	private void FriendUIController_OnShowPlayerInfo(UserSummary _1, Vector3 _1, PostionType _1)
	{
		if (!(m_playerContext.GamePlayer._0024PeD() != _1.UserId))
		{
			return;
		}
		BusinessCardGetNetTask businessCardGetNetTask = new BusinessCardGetNetTask(_1.UserId);
		businessCardGetNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardGetNetTask businessCardGetNetTask2 = task as BusinessCardGetNetTask;
			if (businessCardGetNetTask2.Result == 0)
			{
				OnShowPlayerSimpleInfo(businessCardGetNetTask2.BusinessCard, _1, _1, _1);
			}
			else
			{
				ShowErrorMessage(businessCardGetNetTask2.Result);
			}
		};
		businessCardGetNetTask.Start();
	}

	private void FriendUIController_OnAddFriend(List<string> _1)
	{
		FriendAddNetTask friendAddNetTask = new FriendAddNetTask(_1);
		friendAddNetTask.EventOnStop += (Task task) =>
		{
			FriendAddNetTask friendAddNetTask2 = task as FriendAddNetTask;
			m_invitedRecommendFriendIDList.AddRange(_1);
			m_tmpInvitedList.AddRange(_1);
			if (friendAddNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_InviteFriendSuccess);
				FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend);
			}
			else
			{
				ShowErrorMessage(friendAddNetTask2.Result);
			}
		};
		friendAddNetTask.Start();
	}

	private void FriendUIController_OnFriendInviteAceept(List<string> _1)
	{
		FriendInviteAcceptNetTask friendInviteAcceptNetTask = new FriendInviteAcceptNetTask(_1);
		friendInviteAcceptNetTask.EventOnStop += (Task task) =>
		{
			FriendInviteAcceptNetTask friendInviteAcceptNetTask2 = task as FriendInviteAcceptNetTask;
			if (friendInviteAcceptNetTask2.Result == 0)
			{
				FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend | FriendSocialRelationFlag.Invited);
			}
			else if (friendInviteAcceptNetTask2.Result == 4111)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_FriendIsFull), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4113)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_AlreadyIsFriend), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4114)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_AlreadyBlock), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4115)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_BeBlockedInvite), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4118)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_BeInvited), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4120)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_BeBlockedFriend), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else
			{
				ShowErrorMessage(friendInviteAcceptNetTask2.Result);
			}
		};
		friendInviteAcceptNetTask.Start();
	}

	private void FriendUIController_OnFriendInviteDecline(List<string> _1)
	{
		FriendInviteDeclineNetTask friendInviteDeclineNetTask = new FriendInviteDeclineNetTask(_1);
		friendInviteDeclineNetTask.EventOnStop += (Task task) =>
		{
			FriendInviteDeclineNetTask friendInviteDeclineNetTask2 = task as FriendInviteDeclineNetTask;
			if (friendInviteDeclineNetTask2.Result == 0)
			{
				FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Invited);
			}
			else
			{
				ShowErrorMessage(friendInviteDeclineNetTask2.Result);
			}
		};
		friendInviteDeclineNetTask.Start();
	}

	private void FriendUIController_OnUnblockPlayer(string _1)
	{
		m_unblockPlayerUserId = _1;
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_ConfirmUnblockPlayer), UnblockPlayerCallback, null);
	}

	private void UnblockPlayerCallback()
	{
		PlayerUnblockNetTask playerUnblockNetTask = new PlayerUnblockNetTask(m_unblockPlayerUserId);
		playerUnblockNetTask.EventOnStop += (Task task) =>
		{
			PlayerUnblockNetTask playerUnblockNetTask2 = task as PlayerUnblockNetTask;
			if (playerUnblockNetTask2.Result == 0)
			{
				FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Block);
				ShowMessage(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Friend_UnblockPlayerSuccess));
			}
			else
			{
				ShowErrorMessage(playerUnblockNetTask2.Result);
			}
		};
		playerUnblockNetTask.Start();
	}

	private void FriendUIController_OnFindFriend(int _1, string _1)
	{
		FriendFindNetTask friendFindNetTask = new FriendFindNetTask(_1, _1);
		friendFindNetTask.EventOnStop += (Task task) =>
		{
			FriendFindNetTask friendFindNetTask2 = task as FriendFindNetTask;
			if (friendFindNetTask2.Result == 0)
			{
				m_friendUIController.SetFindFriendList(m_playerContext.GamePlayer._0024YRd());
			}
			else
			{
				ShowErrorMessage(friendFindNetTask2.Result);
			}
		};
		friendFindNetTask.Start();
	}

	private void SetCurrentFindFriendList()
	{
		m_findFriendList.Clear();
		foreach (UserSummary i in m_playerContext.GamePlayer._0024YRd())
		{
			if (m_tmpInvitedList.FindIndex((string text) => text == i.UserId) < 0)
			{
				m_findFriendList.Add(i);
			}
		}
		m_friendUIController.SetFindFriendList(m_findFriendList);
	}

	private void FriendUIController_OnGetRecommendFriendList()
	{
		FriendSuggestedNetTask friendSuggestedNetTask = new FriendSuggestedNetTask();
		friendSuggestedNetTask.EventOnStop += (Task task) =>
		{
			FriendSuggestedNetTask friendSuggestedNetTask2 = task as FriendSuggestedNetTask;
			if (friendSuggestedNetTask2.Result == 0)
			{
				m_invitedRecommendFriendIDList.Clear();
				m_friendUIController.SetRecommendFriendsList(m_playerContext.GamePlayer._0024zRd());
			}
			else
			{
				ShowErrorMessage(friendSuggestedNetTask2.Result);
			}
		};
		friendSuggestedNetTask.Start();
	}

	private void SetCurrentRecommedFriendList()
	{
		m_recommendFriendList.Clear();
		foreach (UserSummary i in m_playerContext.GamePlayer._0024zRd())
		{
			if (m_invitedRecommendFriendIDList.FindIndex((string text) => text == i.UserId) < 0)
			{
				m_recommendFriendList.Add(i);
			}
		}
		m_friendUIController.SetRecommendFriendsList(m_recommendFriendList);
	}

	private void FriendUIController_OnGetAllGroup()
	{
		FriendGroupAllGetNetTask friendGroupAllGetNetTask = new FriendGroupAllGetNetTask();
		friendGroupAllGetNetTask.EventOnStop += (Task task) =>
		{
			FriendGroupAllGetNetTask friendGroupAllGetNetTask2 = task as FriendGroupAllGetNetTask;
			if (friendGroupAllGetNetTask2.Result != 0)
			{
				ShowErrorMessage(friendGroupAllGetNetTask2.Result);
			}
		};
		friendGroupAllGetNetTask.Start();
	}

	private void FriendUIController_OnChat(UserSummary _1)
	{
		ChatUITask.StartPrivateChat(_1);
	}

	private void FriendUIController_OnClickExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Friend);
	}

	private void FriendUIController_OnFinishStateFriendshipPoint(string _1)
	{
	}

	private void FriendUIController_OnSendFriendshipPoint(string _1)
	{
		FriendReputationSendNetTask friendReputationSendNetTask = new FriendReputationSendNetTask(_1);
		friendReputationSendNetTask.EventOnStop += (Task task) =>
		{
			FriendReputationSendNetTask friendReputationSendNetTask2 = task as FriendReputationSendNetTask;
			if (friendReputationSendNetTask2.Result == 0)
			{
				ShowMessageForFriendshipPointSend(friendReputationSendNetTask2.Added);
			}
			else
			{
				ShowErrorMessage(friendReputationSendNetTask2.Result);
			}
			Debug.Log($"发送单个好友名声值：{friendReputationSendNetTask2.Result}, userID {_1}");
			FriendUIController_OnShowPanel(FriendPanelType.Friend);
		};
		friendReputationSendNetTask.Start();
	}

	private void FriendUIController_OnGetFriendshipPoint(string _1)
	{
		if (!m_playerContext.GamePlayer._0024UOD(_1, out var _2) && _2 == 4156)
		{
			ShowErrorMessage(_2);
			return;
		}
		FriendReputationReceiveNetTask friendReputationReceiveNetTask = new FriendReputationReceiveNetTask(_1);
		friendReputationReceiveNetTask.EventOnStop += (Task task) =>
		{
			FriendReputationReceiveNetTask friendReputationReceiveNetTask2 = task as FriendReputationReceiveNetTask;
			if (friendReputationReceiveNetTask2.Result == 0)
			{
				ShowMessageForFriendshipPointReceive(1);
			}
			else
			{
				ShowErrorMessage(friendReputationReceiveNetTask2.Result);
			}
			Debug.Log($"领取单个好友名声值：{friendReputationReceiveNetTask2.Result}, userID {_1}");
			FriendUIController_OnShowPanel(FriendPanelType.Friend);
		};
		friendReputationReceiveNetTask.Start();
	}

	private void FriendUIController_OnSendAllFriendshipPoint()
	{
		FriendReputationSendAllNetTask friendReputationSendAllNetTask = new FriendReputationSendAllNetTask();
		friendReputationSendAllNetTask.EventOnStop += (Task task) =>
		{
			FriendReputationSendAllNetTask friendReputationSendAllNetTask2 = task as FriendReputationSendAllNetTask;
			if (friendReputationSendAllNetTask2.Result == 0)
			{
				ShowMessageForFriendshipPointSend(friendReputationSendAllNetTask2.Added);
			}
			else
			{
				ShowErrorMessage(friendReputationSendAllNetTask2.Result);
			}
			Debug.Log($"全部发送好友名声值：{friendReputationSendAllNetTask2.Result}");
			FriendUIController_OnShowPanel(FriendPanelType.Friend);
		};
		friendReputationSendAllNetTask.Start();
	}

	private void FriendUIController_OnGetAllFriendshipPoint()
	{
		if (!m_playerContext.GamePlayer._0024wOD(out var ) &&  == 4156)
		{
			ShowErrorMessage();
			return;
		}
		FriendReputationReceiveAllNetTask friendReputationReceiveAllNetTask = new FriendReputationReceiveAllNetTask();
		friendReputationReceiveAllNetTask.EventOnStop += (Task task) =>
		{
			FriendReputationReceiveAllNetTask friendReputationReceiveAllNetTask2 = task as FriendReputationReceiveAllNetTask;
			if (friendReputationReceiveAllNetTask2.Result == 0)
			{
				ShowMessageForFriendshipPointReceive(friendReputationReceiveAllNetTask2.RecvList.Length);
			}
			else
			{
				ShowErrorMessage(friendReputationReceiveAllNetTask2.Result);
			}
			Debug.Log($"全部领取好友名声值：{friendReputationReceiveAllNetTask2.Result}, RecvList {JsonConvert.SerializeObject(friendReputationReceiveAllNetTask2.RecvList)}");
			FriendUIController_OnShowPanel(FriendPanelType.Friend);
		};
		friendReputationReceiveAllNetTask.Start();
	}

	private int FriendUIController_Sort(UserSummary _1, UserSummary _1)
	{
		int num = (_1.Online ? 1 : 0);
		int num2 = (_1.Online ? 1 : 0) - num;
		int num3 = _1.AllCharBattlePower - _1.AllCharBattlePower;
		int result = 1;
		if (num2 != 0)
		{
			result = num2;
		}
		else if (num3 != 0)
		{
			result = num3;
		}
		return result;
	}
}
