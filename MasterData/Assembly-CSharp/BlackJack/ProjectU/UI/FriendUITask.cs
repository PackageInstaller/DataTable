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

public sealed class FriendUITask(string p1) : UITask(typeof(FriendUITask).Name)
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

	public static FriendUITask StartTask(UIIntent p1, Action p2)
	{
		_ = GameManager.Instance.PlayerContext;
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Friend))
		{
			return null;
		}
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FriendUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is FriendUITask result))
		{
			Debug.LogError("start FriendUITask error! ");
			return null;
		}
		return result;
	}

	public static bool IsFriendshipGivingFunctionOpen(bool p1 = false)
	{
		return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FriendshipGiving, p1);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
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
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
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
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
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
		return base.OnNewIntent(p1, p2);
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

	private void OnAidSetCharacters(List<int> p1)
	{
		PlayUIProcess(m_friendUIController.GetFriendHelperCloseProcess());
		FriendAidSetCharactersNetTask friendAidSetCharactersNetTask = new FriendAidSetCharactersNetTask(p1);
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

	private void OnFriendGetSocialRelation(int p1)
	{
		m_currPipeLineCtx.m_blockGlobalUIInput = false;
		StartUpdatePipeLine(null, p2: true);
	}

	private void OnFriendReceivedReputationNtf(string p1)
	{
		if (State == TaskState.Running)
		{
			Debug.Log($"OnFriendReceivedReputationNtf FriendUITask, giverUserId: {p1}");
			FriendUIController_OnShowPanel(m_panelType);
		}
	}

	private void FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag p1 = FriendSocialRelationFlag.All)
	{
		StartUpdatePipeLine(null, p2: true);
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
		m_friendUIController.InitViews(m_playerContext.GamePlayer._0024BXd().Count);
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
		PlayUIProcess(m_friendUIController.GetFriendHelperCloseProcess(p1: true));
		Pause();
		ReturnPrevUITask();
	}

	private void CleanCache()
	{
		m_recentChatPlayerList.Clear();
		m_tmpInvitedList.Clear();
	}

	private void FriendUIController_OnShowHelp(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Friend);
	}

	public void UpdateRedPoint()
	{
		List<UserSummary> list = m_playerContext.GamePlayer._0024dXd();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_FRIEND_APPLY, list.Count);
		if (IsFriendshipGivingFunctionOpen())
		{
			bool flag = m_playerContext.GamePlayer._0024pXd(out var _);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_FRIEND_GIVE_ALL, flag ? 1 : 0);
			bool flag2 = m_playerContext.GamePlayer._0024ovD(out var _);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_FRIEND_RECEIVE_ALL, flag2 ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_FRIEND_GIVE_ALL, 0);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_FRIEND_RECEIVE_ALL, 0);
		}
	}

	private void UpdatePanel()
	{
		if (m_panelType == FriendPanelType.Friend)
		{
			m_friendUIController.SetFriendPanel(m_playerContext.GamePlayer._0024BXd());
		}
		else if (m_panelType == FriendPanelType.AcrossServerFriend)
		{
			m_friendUIController.SetAcrossServerFriendPanel(m_playerContext.GamePlayer._0024cXd());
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
				m_friendUIController.SetShieldPanel(m_playerContext.GamePlayer._0024CXd());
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
				m_friendUIController.SetApplyFriendsList(m_playerContext.GamePlayer._0024dXd());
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

	private void FriendUIController_OnShowPanel(FriendPanelType p1)
	{
		bool p2 = p1 == FriendPanelType.FriendHelper;
		m_friendUIController.ToggleFriendHelperMode(p2);
		m_panelType = p1;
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

	private void OnShowPlayerSimpleInfo(BusinessCard p1, UserSummary p2, Vector3 p3, PostionType p4)
	{
		PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(p2, p3, p4, m_currIntent);
		if (playerSimpleInfoUITask != null)
		{
			playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
			playerSimpleInfoUITask.EventOnGetSocialRelation += PlayerSimpleInfoUITask_GetSocialRelation;
			playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnGetSocialRelation -= PlayerSimpleInfoUITask_GetSocialRelation;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetSocialRelation()
	{
		FriendUIController_OnGetSocialRelation();
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	private void ShowErrorMessage(int p1)
	{
		m_friendUIController.ShowFriendShipPointTip(ConfigDataUtils._0024Thb(p1));
	}

	private void ShowMessage(string p1)
	{
		m_friendUIController.ShowFriendShipPointTip(p1);
	}

	private void ShowMessageForFriendshipPointSend(int p1)
	{
		if (p1 > 0)
		{
			CommonUITask.Instance.ShowReputationGet(p1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ReceiveReputation), p1));
		}
	}

	private void ShowMessageForFriendshipPointReceive(int p1)
	{
		if (p1 > 0)
		{
			int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendReceiveEnergyValue) * p1;
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuyEnergyTip4), num));
		}
	}

	private void OnGetSocialRelation(FriendSocialRelationFlag p1 = FriendSocialRelationFlag.All)
	{
		FriendUIController_OnGetUserSummary(m_playerContext.GamePlayer._0024EpD(), p2: true, () =>
		{
			GetFriendSocialRelationNetTask getFriendSocialRelationNetTask = new GetFriendSocialRelationNetTask(p1);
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

	private void FriendUIController_OnGetUserSummary(List<string> p1, bool p2, Action p3 = null)
	{
		if (p1.Count == 0)
		{
			m_recentChatPlayerList.Clear();
			if (p3 != null)
			{
				p3();
			}
			p3 = null;
			return;
		}
		GetUserSummaryNetTask getUserSummaryNetTask = new GetUserSummaryNetTask(p1);
		getUserSummaryNetTask.EventOnStop += (Task task) =>
		{
			GetUserSummaryNetTask getUserSummaryNetTask2 = task as GetUserSummaryNetTask;
			if (getUserSummaryNetTask2.Result == 0)
			{
				if (p2)
				{
					m_recentChatPlayerList = getUserSummaryNetTask2.m_summaries;
					m_recentChatPlayerList.Sort(FriendUIController_Sort);
				}
				if (p3 != null)
				{
					p3();
				}
				p3 = null;
			}
			else
			{
				ShowErrorMessage(getUserSummaryNetTask2.Result);
			}
		};
		getUserSummaryNetTask.Start();
	}

	private void FriendUIController_OnShowPlayerInfo(UserSummary p1, Vector3 p2, PostionType p3)
	{
		if (!(m_playerContext.GamePlayer._0024qkD() != p1.UserId))
		{
			return;
		}
		BusinessCardGetNetTask businessCardGetNetTask = new BusinessCardGetNetTask(p1.UserId);
		businessCardGetNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardGetNetTask businessCardGetNetTask2 = task as BusinessCardGetNetTask;
			if (businessCardGetNetTask2.Result == 0)
			{
				OnShowPlayerSimpleInfo(businessCardGetNetTask2.BusinessCard, p1, p2, p3);
			}
			else
			{
				ShowErrorMessage(businessCardGetNetTask2.Result);
			}
		};
		businessCardGetNetTask.Start();
	}

	private void FriendUIController_OnAddFriend(List<string> p1)
	{
		FriendAddNetTask friendAddNetTask = new FriendAddNetTask(p1);
		friendAddNetTask.EventOnStop += (Task task) =>
		{
			FriendAddNetTask friendAddNetTask2 = task as FriendAddNetTask;
			m_invitedRecommendFriendIDList.AddRange(p1);
			m_tmpInvitedList.AddRange(p1);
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

	private void FriendUIController_OnFriendInviteAceept(List<string> p1)
	{
		FriendInviteAcceptNetTask friendInviteAcceptNetTask = new FriendInviteAcceptNetTask(p1);
		friendInviteAcceptNetTask.EventOnStop += (Task task) =>
		{
			FriendInviteAcceptNetTask friendInviteAcceptNetTask2 = task as FriendInviteAcceptNetTask;
			if (friendInviteAcceptNetTask2.Result == 0)
			{
				FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Friend | FriendSocialRelationFlag.Invited);
			}
			else if (friendInviteAcceptNetTask2.Result == 4111)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_FriendIsFull), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4113)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_AlreadyIsFriend), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4114)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_AlreadyBlock), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4115)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_BeBlockedInvite), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4118)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_BeInvited), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else if (friendInviteAcceptNetTask2.Result == 4120)
			{
				ShowMessage(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_BeBlockedFriend), friendInviteAcceptNetTask2.FailedUser.Name));
			}
			else
			{
				ShowErrorMessage(friendInviteAcceptNetTask2.Result);
			}
		};
		friendInviteAcceptNetTask.Start();
	}

	private void FriendUIController_OnFriendInviteDecline(List<string> p1)
	{
		FriendInviteDeclineNetTask friendInviteDeclineNetTask = new FriendInviteDeclineNetTask(p1);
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

	private void FriendUIController_OnUnblockPlayer(string p1)
	{
		m_unblockPlayerUserId = p1;
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_ConfirmUnblockPlayer), UnblockPlayerCallback, null);
	}

	private void UnblockPlayerCallback()
	{
		PlayerUnblockNetTask playerUnblockNetTask = new PlayerUnblockNetTask(m_unblockPlayerUserId);
		playerUnblockNetTask.EventOnStop += (Task p1) =>
		{
			PlayerUnblockNetTask playerUnblockNetTask2 = p1 as PlayerUnblockNetTask;
			if (playerUnblockNetTask2.Result == 0)
			{
				FriendUIController_OnGetSocialRelation(FriendSocialRelationFlag.Block);
				ShowMessage(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_UnblockPlayerSuccess));
			}
			else
			{
				ShowErrorMessage(playerUnblockNetTask2.Result);
			}
		};
		playerUnblockNetTask.Start();
	}

	private void FriendUIController_OnFindFriend(int p1, string p2)
	{
		FriendFindNetTask friendFindNetTask = new FriendFindNetTask(p1, p2);
		friendFindNetTask.EventOnStop += (Task task) =>
		{
			FriendFindNetTask friendFindNetTask2 = task as FriendFindNetTask;
			if (friendFindNetTask2.Result == 0)
			{
				m_friendUIController.SetFindFriendList(m_playerContext.GamePlayer._0024EXd());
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
		foreach (UserSummary i in m_playerContext.GamePlayer._0024EXd())
		{
			if (m_tmpInvitedList.FindIndex((string p1) => p1 == i.UserId) < 0)
			{
				m_findFriendList.Add(i);
			}
		}
		m_friendUIController.SetFindFriendList(m_findFriendList);
	}

	private void FriendUIController_OnGetRecommendFriendList()
	{
		FriendSuggestedNetTask friendSuggestedNetTask = new FriendSuggestedNetTask();
		friendSuggestedNetTask.EventOnStop += (Task p1) =>
		{
			FriendSuggestedNetTask friendSuggestedNetTask2 = p1 as FriendSuggestedNetTask;
			if (friendSuggestedNetTask2.Result == 0)
			{
				m_invitedRecommendFriendIDList.Clear();
				m_friendUIController.SetRecommendFriendsList(m_playerContext.GamePlayer._0024fXd());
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
		foreach (UserSummary i in m_playerContext.GamePlayer._0024fXd())
		{
			if (m_invitedRecommendFriendIDList.FindIndex((string p1) => p1 == i.UserId) < 0)
			{
				m_recommendFriendList.Add(i);
			}
		}
		m_friendUIController.SetRecommendFriendsList(m_recommendFriendList);
	}

	private void FriendUIController_OnGetAllGroup()
	{
		FriendGroupAllGetNetTask friendGroupAllGetNetTask = new FriendGroupAllGetNetTask();
		friendGroupAllGetNetTask.EventOnStop += (Task p1) =>
		{
			FriendGroupAllGetNetTask friendGroupAllGetNetTask2 = p1 as FriendGroupAllGetNetTask;
			if (friendGroupAllGetNetTask2.Result != 0)
			{
				ShowErrorMessage(friendGroupAllGetNetTask2.Result);
			}
		};
		friendGroupAllGetNetTask.Start();
	}

	private void FriendUIController_OnChat(UserSummary p1)
	{
		ChatUITask.StartPrivateChat(p1);
	}

	private void FriendUIController_OnClickExplainCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Friend);
	}

	private void FriendUIController_OnFinishStateFriendshipPoint(string p1)
	{
	}

	private void FriendUIController_OnSendFriendshipPoint(string p1)
	{
		FriendReputationSendNetTask friendReputationSendNetTask = new FriendReputationSendNetTask(p1);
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
			Debug.Log($"发送单个好友名声值：{friendReputationSendNetTask2.Result}, userID {p1}");
			FriendUIController_OnShowPanel(FriendPanelType.Friend);
		};
		friendReputationSendNetTask.Start();
	}

	private void FriendUIController_OnGetFriendshipPoint(string p1)
	{
		if (!m_playerContext.GamePlayer._0024MvD(p1, out var p2) && p2 == 4156)
		{
			ShowErrorMessage(p2);
			return;
		}
		FriendReputationReceiveNetTask friendReputationReceiveNetTask = new FriendReputationReceiveNetTask(p1);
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
			Debug.Log($"领取单个好友名声值：{friendReputationReceiveNetTask2.Result}, userID {p1}");
			FriendUIController_OnShowPanel(FriendPanelType.Friend);
		};
		friendReputationReceiveNetTask.Start();
	}

	private void FriendUIController_OnSendAllFriendshipPoint()
	{
		FriendReputationSendAllNetTask friendReputationSendAllNetTask = new FriendReputationSendAllNetTask();
		friendReputationSendAllNetTask.EventOnStop += (Task p1) =>
		{
			FriendReputationSendAllNetTask friendReputationSendAllNetTask2 = p1 as FriendReputationSendAllNetTask;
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
		if (!m_playerContext.GamePlayer._0024ovD(out var p) && p == 4156)
		{
			ShowErrorMessage(p);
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

	private int FriendUIController_Sort(UserSummary p1, UserSummary p2)
	{
		int num = (p1.Online ? 1 : 0);
		int num2 = (p2.Online ? 1 : 0) - num;
		int num3 = p2.AllCharBattlePower - p1.AllCharBattlePower;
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
