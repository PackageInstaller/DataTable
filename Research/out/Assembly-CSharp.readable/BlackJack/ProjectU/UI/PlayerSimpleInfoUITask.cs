using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerSimpleInfoUITask(string p1) : UITask(p1)
{
	public enum PlayerSimpleInfoFromType
	{
		Friend,
		Chat,
		Guide
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PlayerSimpleInfoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/PlayerInformationPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerSimpleInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerSimpleInfoUIController"),
			m_ctrlName = "PlayerSimpleInfoUIController"
		}
	};

	protected UserSummary m_userSummary;

	private PlayerSimpleInfoFromType m_panelFromType;

	private UIIntent m_returnUITaskIntent;

	private Vector3 m_panelPos = Vector3.zero;

	private PostionType m_showPanelType = PostionType.Right;

	private List<string> m_friendAddList = new List<string>();

	private string m_deleteFriendUserID;

	private PlayerSimpleInfoUIController m_mainCtrl;

	public const string Params_PanelPos = "PlayerSimpleInfoPanelPostion";

	public const string Params_PanelType = "PlayerSimpleInfoPanelType";

	public const string Params_ReturnToIntent = "PlayerSimpleInfoReturnToIntent";

	public const string Params_PanelFrom = "PlayerSimplePanelFrom";

	public const string Params_PanelUserSummary = "PlayerSimpleInfoSummar";

	public const string Params_CardInfo = "PlayerSimpleBusinessCardInfo";

	public const string ModeParams_Stranger = "StrangerInfoMode";

	public const string ModeParams_Friend = "FriendInfoMode";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public event Action<PlayerSimpleInfoUITask> EventOnClose;

	public event Action EventOnGetSocialRelation;

	public event Action<UserSummary> EventOnPrivateChatButtonClick;

	public event Action EventOnBlockUser;

	public event Action<PlayerSimpleInfoUITask, UserSummary> EventOnBusinessCard;

	public event Action<PlayerSimpleInfoUITask, UserSummary> EventOnReport;

	public static void ShowPlayerSimpleInfoWithNet(string p1, Vector3 p2, PostionType p3 = PostionType.Right, UIIntent p4 = null, PlayerSimpleInfoFromType p5 = PlayerSimpleInfoFromType.Friend, Action p6 = null)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!(p1 != projectUPlayerContext.GamePlayer._0024qkD()))
		{
			return;
		}
		BusinessCardGetNetTask netTask = new BusinessCardGetNetTask(p1);
		netTask.EventOnStop += (Task task) =>
		{
			if ((task as BusinessCardGetNetTask).Result == 0)
			{
				ShowPlayerSimpleInfoPanel(netTask.BusinessCard.Summary, p2, p3, p4, p5);
				if (p6 != null)
				{
					p6();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		};
		netTask.Start();
	}

	public static PlayerSimpleInfoUITask ShowPlayerSimpleInfoPanel(UserSummary p1, Vector3 p2, PostionType p3 = PostionType.Right, UIIntent p4 = null, PlayerSimpleInfoFromType p5 = PlayerSimpleInfoFromType.Friend)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PlayerSimpleInfoUITask).Name);
		uIIntentCustom.SetParam("PlayerSimpleInfoPanelPostion", p2);
		uIIntentCustom.SetParam("PlayerSimpleInfoPanelType", p3);
		uIIntentCustom.SetParam("PlayerSimpleInfoReturnToIntent", p4);
		uIIntentCustom.SetParam("PlayerSimpleInfoSummar", p1);
		uIIntentCustom.SetParam("PlayerSimplePanelFrom", p5);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as PlayerSimpleInfoUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegiterUIEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override void InitlizeBeforeManagerStartIt()
	{
		base.InitlizeBeforeManagerStartIt();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			if (uIIntentCustom.TryGetParam("PlayerSimpleInfoPanelPostion", out var p2))
			{
				m_panelPos = (Vector3)p2;
			}
			if (uIIntentCustom.TryGetParam("PlayerSimpleInfoPanelType", out var p3))
			{
				m_showPanelType = (PostionType)p3;
			}
			if (uIIntentCustom.TryGetParam("PlayerSimpleInfoReturnToIntent", out var p4))
			{
				m_returnUITaskIntent = (UIIntent)p4;
			}
			m_userSummary = uIIntentCustom.GetClassParam<UserSummary>("PlayerSimpleInfoSummar");
			m_panelFromType = uIIntentCustom.GetStructParam<PlayerSimpleInfoFromType>("PlayerSimplePanelFrom");
		}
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
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PlayerSimpleInfoUIController;
		if (m_mainCtrl != null)
		{
			RegisterUIEvent();
		}
	}

	private void RegisterUIEvent()
	{
		m_mainCtrl.EventOnWatchCardButtonClick += PlayerSimpleInfoUIController_OnWatchCard;
		m_mainCtrl.EventOnPrivateChatButtonClick += PlayerSimpleInfoUIController_OnPrivateChat;
		m_mainCtrl.EventOnAddFriendButtonClick += PlayerSimpleInfoUIController_OnAddFriend;
		m_mainCtrl.EventOnDeleteFriendButtonClick += PlayerSimpleInfoUIController_OnDeleteFriend;
		m_mainCtrl.EventOnLikeButtonClick += PlayerSimpleInfoUIController_OnLike;
		m_mainCtrl.EventOnBlockButtonClick += PlayerSimpleInfoUIController_OnBlock;
		m_mainCtrl.EventOnBGButtonClick += PlayerSimpleInfoUIController_OnReturn;
		m_mainCtrl.EventOnReportButtonClick += PlayerSimpleInfoUIController_OnReport;
		m_mainCtrl.EventOnRecruitBtnClick += PlayerSimpleInfoUIController_OnRecruit;
		m_mainCtrl.EventOnPvpButtonClick += PlayerSimpleInfoUIController_OnPvp;
		m_mainCtrl.EventOnPeakArenaPVPButtonClick += PlayerSimpleInfoUIController_OnPeakArenaPVP;
	}

	private void UnRegiterUIEvent()
	{
		m_mainCtrl.EventOnWatchCardButtonClick -= PlayerSimpleInfoUIController_OnWatchCard;
		m_mainCtrl.EventOnPrivateChatButtonClick -= PlayerSimpleInfoUIController_OnPrivateChat;
		m_mainCtrl.EventOnAddFriendButtonClick -= PlayerSimpleInfoUIController_OnAddFriend;
		m_mainCtrl.EventOnDeleteFriendButtonClick -= PlayerSimpleInfoUIController_OnDeleteFriend;
		m_mainCtrl.EventOnLikeButtonClick -= PlayerSimpleInfoUIController_OnLike;
		m_mainCtrl.EventOnBlockButtonClick -= PlayerSimpleInfoUIController_OnBlock;
		m_mainCtrl.EventOnBGButtonClick -= PlayerSimpleInfoUIController_OnReturn;
		m_mainCtrl.EventOnReportButtonClick -= PlayerSimpleInfoUIController_OnReport;
		m_mainCtrl.EventOnRecruitBtnClick -= PlayerSimpleInfoUIController_OnRecruit;
		m_mainCtrl.EventOnPvpButtonClick -= PlayerSimpleInfoUIController_OnPvp;
		m_mainCtrl.EventOnPeakArenaPVPButtonClick -= PlayerSimpleInfoUIController_OnPeakArenaPVP;
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom)
		{
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_mainCtrl.ShowOrHide(p1: true);
			}
			bool p = IsInBattle();
			bool p2 = false;
			bool p3 = false;
			bool p4 = m_playerContext.GamePlayer._0024GXd(m_userSummary.UserId);
			m_mainCtrl.UpdatePlayerInfo(m_userSummary, p4, p3, p, p2, m_panelFromType);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void PlayerSimpleInfoUIController_OnWatchCard(string p1)
	{
		if (EventOnBusinessCard != null)
		{
			EventOnBusinessCard(this, m_userSummary);
		}
		ClosePanel();
	}

	private void PlayerSimpleInfoUIController_OnPrivateChat()
	{
		ChatUITask.StartPrivateChat(m_userSummary);
		if (EventOnPrivateChatButtonClick != null)
		{
			EventOnPrivateChatButtonClick(m_userSummary);
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.PlayerSimpleUI_PrivateChat, m_userSummary);
		ClosePanel();
	}

	private void PlayerSimpleInfoUIController_OnReport(UserSummary p1)
	{
		if (EventOnReport != null)
		{
			EventOnReport(this, p1);
		}
	}

	private void PlayerSimpleInfoUIController_OnPvp(UserSummary p1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FriendPVP))
		{
			WaitPVPReplyUITask.StartTaskWithNet(p1, (m_panelFromType == PlayerSimpleInfoFromType.Guide) ? ArenaBattleMode.Guild : ArenaBattleMode.Friend);
		}
	}

	private void PlayerSimpleInfoUIController_OnPeakArenaPVP(UserSummary p1, bool p2)
	{
		PeakArenaUtils.ComparePracticeBattle(p1, ArenaBattleMode.Friend, p2);
	}

	private void PlayerSimpleInfoUIController_OnRecruit(UserSummary p1)
	{
		if (p1 == null)
		{
			return;
		}
		GuildSendInviteNetWork guildSendInviteNetWork = new GuildSendInviteNetWork(p1.UserId);
		guildSendInviteNetWork.EventOnStop += (Task task) =>
		{
			if (task is GuildSendInviteNetWork guildSendInviteNetWork2)
			{
				if (guildSendInviteNetWork2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildInviteSuccess);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(guildSendInviteNetWork2.Result);
				}
			}
		};
		guildSendInviteNetWork.Start();
	}

	private void PlayerSimpleInfoUIController_OnDeleteFriend(UserSummary p1)
	{
		m_deleteFriendUserID = p1.UserId;
		MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Friend_ConfirmDeleteFriend), p1.Name), OnDeleteFreindDialogBoxCallback, null);
	}

	private void OnDeleteFreindDialogBoxCallback()
	{
		FriendDeleteNetTask friendDeleteNetTask = new FriendDeleteNetTask(m_deleteFriendUserID);
		friendDeleteNetTask.EventOnStop += (Task p1) =>
		{
			FriendDeleteNetTask friendDeleteNetTask2 = p1 as FriendDeleteNetTask;
			if (friendDeleteNetTask2.Result == 0)
			{
				if (EventOnGetSocialRelation != null)
				{
					EventOnGetSocialRelation();
				}
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_DeleteFriendSuccess);
				PlayerSimpleInfoUIController_OnReturn();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(friendDeleteNetTask2.Result);
			}
		};
		friendDeleteNetTask.Start();
	}

	private void PlayerSimpleInfoUIController_OnAddFriend(string p1)
	{
		m_friendAddList.Clear();
		m_friendAddList.Add(p1);
		FriendAddNetTask friendAddNetTask = new FriendAddNetTask(m_friendAddList);
		friendAddNetTask.EventOnStop += (Task task) =>
		{
			FriendAddNetTask friendAddNetTask2 = task as FriendAddNetTask;
			if (friendAddNetTask2.Result == 0)
			{
				if (EventOnGetSocialRelation != null)
				{
					EventOnGetSocialRelation();
				}
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_InviteFriendSuccess);
				PlayerSimpleInfoUIController_OnReturn();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(friendAddNetTask2.Result);
			}
		};
		friendAddNetTask.Start();
	}

	private void PlayerSimpleInfoUIController_OnBlock(string p1)
	{
		if (m_playerContext.GamePlayer._0024qkD() != p1)
		{
			PlayerBlockNetTask playerBlockNetTask = new PlayerBlockNetTask(p1);
			playerBlockNetTask.EventOnStop += (Task task) =>
			{
				PlayerBlockNetTask playerBlockNetTask2 = task as PlayerBlockNetTask;
				if (playerBlockNetTask2.Result == 0)
				{
					if (EventOnBlockUser != null)
					{
						EventOnBlockUser();
					}
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Friend_BlockSuccess);
					PlayerSimpleInfoUIController_OnReturn();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(playerBlockNetTask2.Result);
				}
			};
			playerBlockNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(4101);
		}
	}

	private void PlayerSimpleInfoUIController_OnLike(string p1)
	{
	}

	private void PlayerSimpleInfoUIController_OnReturn()
	{
		m_mainCtrl.ShowOrHide(p1: false);
		ClosePanel();
	}

	private void SetPanelPostion()
	{
		if (!(m_mainCtrl != null))
		{
			return;
		}
		Vector3 panelPosition = m_panelPos;
		Vector2 panelSize = m_mainCtrl.PanelSize;
		Rect viewRect = m_mainCtrl.GetViewRect();
		switch (m_showPanelType)
		{
		case PostionType.UseInput:
			panelPosition = m_panelPos;
			break;
		case PostionType.Left:
		{
			Vector2 point3 = new Vector2(m_panelPos.x, m_panelPos.y - panelSize.y - 0.3f);
			if (viewRect.Contains(point3))
			{
				panelPosition = new Vector3(m_panelPos.x - panelSize.x / 2f, m_panelPos.y - panelSize.y / 2f + 0.3f, m_panelPos.z);
				break;
			}
			Vector2 point4 = new Vector2(m_panelPos.x, m_panelPos.y + panelSize.y + 0.3f);
			panelPosition = ((!viewRect.Contains(point4)) ? new Vector3(m_panelPos.x - panelSize.x / 2f, viewRect.position.y + panelSize.y / 2f + 0.3f, m_panelPos.z) : new Vector3(m_panelPos.x - panelSize.x / 2f, m_panelPos.y + panelSize.y / 2f + 0.3f, m_panelPos.z));
			break;
		}
		case PostionType.Right:
		{
			Vector2 point = new Vector2(m_panelPos.x, m_panelPos.y - panelSize.y - 0.3f);
			if (viewRect.Contains(point))
			{
				panelPosition = new Vector3(m_panelPos.x + panelSize.x / 2f, m_panelPos.y - panelSize.y / 2f + 0.3f, m_panelPos.z);
				break;
			}
			Vector2 point2 = new Vector2(m_panelPos.x, m_panelPos.y + panelSize.y + 0.3f);
			panelPosition = ((!viewRect.Contains(point2)) ? new Vector3(m_panelPos.x + panelSize.x / 2f, viewRect.position.y + panelSize.y / 2f + 0.3f, m_panelPos.z) : new Vector3(m_panelPos.x + panelSize.x / 2f, m_panelPos.y + panelSize.y / 2f + 0.3f, m_panelPos.z));
			break;
		}
		}
		m_mainCtrl.SetPanelPosition(panelPosition);
	}

	private bool IsInBattle()
	{
		return Singleton<BattleManager>.HasInstance;
	}

	public void ClosePanel()
	{
		Pause();
		if (EventOnClose != null)
		{
			EventOnClose(this);
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.PlayerSimpleUI_Close);
	}
}
