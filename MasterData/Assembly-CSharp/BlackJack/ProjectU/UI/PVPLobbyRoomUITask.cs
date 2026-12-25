using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomUITask(string p1) : UITask(p1)
{
	private float? m_guestReadyTime;

	private PVPLobbyRoomUIController m_mainCtrl;

	private float m_lastCDTime;

	private static int? m_lastRoomId;

	private static string m_lastRoomHostUserId = string.Empty;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyRoomUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LiuHuoPrefab_ABS/LiuHuoBanickPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyRoomUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyRoomUIController"),
			m_ctrlName = "PVPLobbyRoomUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PVPLobbyRoomUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			return null;
		}
		return StartTaskInternal(p1, p2);
	}

	private static PVPLobbyRoomUITask StartTaskInternal(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(PVPLobbyRoomUITask).Name);
		PVPLobbyRoomUITask obj = UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as PVPLobbyRoomUITask;
		if (obj == null)
		{
			Debug.LogError("start PVPLobbyRoomUITask error! ");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			return m_currPipeLineCtx.m_isInitPipeLine;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_lastRoomId.HasValue)
		{
			UpdateLastRoomInfo();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyRoomUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_equipBtn", OnEquipBtnClick);
		m_mainCtrl.SetButtonClickListener("m_forbidCharBtn", OnForbidHeroBtnClick);
		m_mainCtrl.SetButtonClickListener("m_changeSettingBtn", OnChangeRoomSettingBtnClick);
		m_mainCtrl.SetButtonClickListener("m_startBtn", OnStartBattleBtnClick);
		m_mainCtrl.SetButtonClickListener("m_guestBtn", OnGuestBtnClick);
		m_mainCtrl.SetButtonClickListener("m_changeMapBtn", OnChangeMapClick);
		m_mainCtrl.m_chatCtrl.SetButtonClickListener("m_sendButton", OnSendButtonClick);
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			UpdateMessageBoxHints();
		}
		m_mainCtrl.UpdateChatInfo(GameStaticVar.gamePlayer._0024daD(PVPLobbyRoomUtil.GetRoomId()), 0, flag);
		m_mainCtrl.UpdateRoomInfo(m_guestReadyTime.Value);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		if (PVPLobbyRoomUtil.HaveRoom())
		{
			MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomQuit.GetString(), SendQuitAndPause, null, MessageBoxType.Normal, p5: true);
		}
		else
		{
			SendQuitAndPause();
		}
	}

	private void SendQuitAndPause()
	{
		MessageBox.Close();
		PVPLobbyRoomUtil.SendQuitRoomReq();
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
			if (!PVPLobbyUtils.IsFuncOpen())
			{
				UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
				UIIntent p3 = ((uIIntentReturnable.PrevTaskIntent is UIIntentReturnable uIIntentReturnable2) ? uIIntentReturnable2.PrevTaskIntent : uIIntentReturnable.PrevTaskIntent);
				UIManager.Instance.ReturnUITask(p3);
			}
			else
			{
				ReturnPrevUITask();
			}
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PVPLobby);
	}

	private void OnChangeRoomSettingBtnClick(UIControllerBase p1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			OnCloseBtnClick(null);
			return;
		}
		PVPLobbyRoomUtil.GetRoomInfo();
		PVPLobbyRoomSettingsUITask.StartUITask(m_currIntent);
	}

	private void OnChangeMapClick(UIControllerBase p1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			OnCloseBtnClick(null);
			return;
		}
		PVPLobbyRoomUtil.GetRoomInfo();
		PVPLobbyRoomSettingsUITask.StartUITask(m_currIntent, PVPLobbyettingsType.Map);
	}

	private void OnStartBattleBtnClick(UIControllerBase p1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			OnCloseBtnClick(null);
			return;
		}
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool isHost = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		bool isGuestReady = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024vKb());
		Action action = () =>
		{
			bool p2 = isHost || !isGuestReady;
			int p3 = 0;
			if (!GameStaticVar.gamePlayer._0024Aee(roomInfo.RoomId, p2, out var _, out p3))
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
			}
			else
			{
				new SendPVPLobbyRoomReadyReqNetTask(roomInfo.RoomId, p2).Send((SendPVPLobbyRoomReadyReqNetTask sendPVPLobbyRoomReadyReqNetTask) =>
				{
					if (sendPVPLobbyRoomReadyReqNetTask.Result != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(sendPVPLobbyRoomReadyReqNetTask.Result);
					}
					UpdateRoomImp(p1: false, p2: true);
				});
			}
		};
		if (!isHost)
		{
			if (isGuestReady)
			{
				MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomTip9.GetString(), () =>
				{
					action();
				}, null, MessageBoxType.Normal, p5: true);
			}
			else
			{
				action();
			}
		}
		else if (!isGuestReady)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomTip6);
		}
		else
		{
			action();
		}
	}

	private void OnEquipBtnClick(UIControllerBase p1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			OnCloseBtnClick(null);
		}
		else
		{
			if (!CanOperateOtherFuns())
			{
				return;
			}
			PVPLobbyBattleModeType pVPLobbyBattleModeType = PVPLobbyRoomUtil.GetRoomInfo().InitInfo._0024oKb();
			switch (pVPLobbyBattleModeType)
			{
			case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus:
				PVPLobbyBuildTeamUtils.PlusModeCnf();
				break;
			case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic:
				PVPLobbyBuildTeamUtils.BanPickModeCnf();
				break;
			}
			int num;
			switch (pVPLobbyBattleModeType)
			{
			case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal:
			{
				EquipSeparatorData equipSeparatorData = new EquipSeparatorData(PVPLobbyBuildTeamUtils.ESType());
				equipSeparatorData.ForbidCharIds = PVPLobbyBuildTeamUtils.ForbiddenChars();
				EquipSeparatorMainUITask.StartUITask(m_currIntent, equipSeparatorData, (bool flag) =>
				{
					if (flag)
					{
						Pause();
					}
				});
				return;
			}
			default:
				num = 1;
				break;
			case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic:
				num = 0;
				break;
			}
			PeakArenaBuildTeamUIController.TeamType p2 = (PeakArenaBuildTeamUIController.TeamType)num;
			PVPLobbyBuildTeamUITask.StartUITask(m_currIntent, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			}, p3: true, p2);
		}
	}

	private void OnForbidHeroBtnClick(UIControllerBase p1)
	{
		PVPLobbyRoomForbidUITask.StartUITask();
	}

	private void OnSendButtonClick(UIControllerBase p1)
	{
		if (Time.realtimeSinceStartup - m_lastCDTime < 0.5f)
		{
			return;
		}
		m_lastCDTime = Time.realtimeSinceStartup;
		string text = CommonUtility.FilterEmoji(m_mainCtrl.m_chatCtrl.GetChatMessage());
		if (string.IsNullOrEmpty(text))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Chat_EnemyMessage);
			return;
		}
		if (text.Length > CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_ChatMessageMaxLength))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Chat_TextTooLong);
			return;
		}
		SendPVPLobbyChatReqNetTask sendPVPLobbyChatReqNetTask = new SendPVPLobbyChatReqNetTask(new ChatContentText
		{
			m_contentType = ChatContentType.Text,
			m_text = text
		});
		sendPVPLobbyChatReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendPVPLobbyChatReqNetTask sendPVPLobbyChatReqNetTask2))
			{
				Debug.LogError("TeamChatMessageSendNetTask == null");
			}
			else
			{
				if (sendPVPLobbyChatReqNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(sendPVPLobbyChatReqNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (sendPVPLobbyChatReqNetTask2.Result == 0)
				{
					m_mainCtrl.m_chatCtrl.ClearAndFocusInputField();
				}
			}
		};
		sendPVPLobbyChatReqNetTask.Start();
	}

	private void OnGuestBtnClick(UIControllerBase p1)
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool num = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		if (guestInfo != null && roomInfo != null)
		{
			roomInfo.PlayerState.get_Item(guestInfo._0024vKb());
		}
		if (!num || guestInfo == null)
		{
			return;
		}
		Action action = () =>
		{
			new SendPVPLobbyRoomKickOffReqNetTask(roomInfo.RoomId, guestInfo._0024vKb()).Send((SendPVPLobbyRoomKickOffReqNetTask sendPVPLobbyRoomKickOffReqNetTask) =>
			{
				if (sendPVPLobbyRoomKickOffReqNetTask.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(sendPVPLobbyRoomKickOffReqNetTask.Result);
				}
				UpdateRoomImp(p1: false, p2: true);
			});
		};
		MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomTip2.GetString(), () =>
		{
			action();
		}, null, MessageBoxType.Normal, p5: true);
	}

	private void OnReceivePVPLobbyMsg(int p1, string p2, ChatInfo p3)
	{
		if (State == TaskState.Running)
		{
			bool p4 = p3.m_playerInfo != null && p3.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD();
			m_mainCtrl.UpdateChatInfo(GameStaticVar.gamePlayer._0024daD(PVPLobbyRoomUtil.GetRoomId()), 1, p4);
		}
	}

	private void OnRecieveUpdateNtf(PVPLobbyRoomUpdateState p1)
	{
		UpdateRoomImp(p1: true, p2: false);
	}

	private void UpdateRoomImp(bool p1, bool p2)
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool flag = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		if (hostPlayerInfo != null)
		{
			roomInfo?.PlayerState.get_Item(hostPlayerInfo._0024vKb());
		}
		bool flag2 = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024vKb());
		if (m_guestReadyTime > float.Epsilon && !flag2)
		{
			if (Time.realtimeSinceStartup - m_guestReadyTime > (float)PVPLobbyRoomUtil.SetUpCnf.StartBattleOT)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomTip10, TipWindowUITask.TipType.Loop);
			}
			else if (flag)
			{
				TipWindowUITask.ShowTipWindow(p1 ? StringTableId.StringTableId_PVPLobbyRoomTip12 : StringTableId.StringTableId_PVPLobbyRoomTip11, TipWindowUITask.TipType.Loop);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(p1 ? StringTableId.StringTableId_PVPLobbyRoomTip11 : StringTableId.StringTableId_PVPLobbyRoomTip12, TipWindowUITask.TipType.Loop);
			}
			m_guestReadyTime = 0f;
		}
		else if (flag2 && m_guestReadyTime < float.Epsilon)
		{
			m_guestReadyTime = Time.realtimeSinceStartup;
		}
		if (State != TaskState.Running)
		{
			return;
		}
		if (roomInfo == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomTip13);
			SendQuitAndPause();
			return;
		}
		if (!p2)
		{
			UpdateMessageBoxHints();
		}
		m_mainCtrl.UpdateRoomInfo(m_guestReadyTime.Value);
	}

	private void OnPVPLobbyRoomModifyAck(int p1)
	{
		if (p1 == 0)
		{
			UpdateRoomImp(p1: false, p2: true);
		}
	}

	private void OnPVPLobbyRoomIgnoreCharAck(int p1)
	{
		if (p1 == 0)
		{
			UpdateRoomImp(p1: false, p2: true);
		}
	}

	private void OnPlayerInitEnd()
	{
		if (State == TaskState.Running && !PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			OnCloseBtnClick(null);
		}
	}

	private void TryApplyForbidChars()
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool num = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		List<int> forbidChars = LocalUserConfig.Instance.Data.PVPLobbyRoomForbidChars;
		if (!num || forbidChars == null || forbidChars.Count < 1)
		{
			return;
		}
		bool flag = false;
		foreach (int item in forbidChars)
		{
			if (!roomInfo._0024QKb(item))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		Action action = () =>
		{
			new SendPVPLobbyRoomIgnoreCharReqNetTask(roomInfo.RoomId, forbidChars).Send((SendPVPLobbyRoomIgnoreCharReqNetTask p1) =>
			{
				if (p1.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(p1.Result);
				}
			});
		};
		MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomTip5.GetString(), () =>
		{
			action();
		}, () =>
		{
			LocalUserConfig.Instance.SavePVPLobbyRoomForbidChars(null);
		});
	}

	private void UpdateMessageBoxHints()
	{
		TryHintRoomHost();
		TryApplyForbidChars();
	}

	private void TryHintRoomHost()
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool flag = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		if (!m_lastRoomId.HasValue || !flag)
		{
			UpdateLastRoomInfo();
			return;
		}
		if (roomInfo != null && roomInfo.RoomId == m_lastRoomId.Value && m_lastRoomHostUserId != GameStaticVar.gamePlayer._0024qkD())
		{
			MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomTip3.GetString(), () =>
			{
			});
		}
		UpdateLastRoomInfo();
	}

	private void UpdateLastRoomInfo()
	{
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		if (roomInfo != null && hostPlayerInfo != null)
		{
			m_lastRoomId = roomInfo.RoomId;
			m_lastRoomHostUserId = hostPlayerInfo._0024vKb();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (!m_guestReadyTime.HasValue)
		{
			m_guestReadyTime = 0f;
		}
	}

	private void RegisterEvent()
	{
		GameStaticVar.playerContext.EventOnPVPLobbyRoomUpdateNtf += OnRecieveUpdateNtf;
		GameStaticVar.playerContext.EventOnPVPLobbyChatNtf += OnReceivePVPLobbyMsg;
		GameStaticVar.playerContext.EventOnPVPLobbyRoomModifyAck += OnPVPLobbyRoomModifyAck;
		GameStaticVar.playerContext.EventOnPVPLobbyRoomIgnoreCharAck += OnPVPLobbyRoomIgnoreCharAck;
		GameStaticVar.playerContext.EventOnPlayerInfoInitEnd += OnPlayerInitEnd;
	}

	private void UnRegisterEvent()
	{
		GameStaticVar.playerContext.EventOnPVPLobbyRoomUpdateNtf -= OnRecieveUpdateNtf;
		GameStaticVar.playerContext.EventOnPVPLobbyChatNtf -= OnReceivePVPLobbyMsg;
		GameStaticVar.playerContext.EventOnPVPLobbyRoomModifyAck -= OnPVPLobbyRoomModifyAck;
		GameStaticVar.playerContext.EventOnPVPLobbyRoomIgnoreCharAck -= OnPVPLobbyRoomIgnoreCharAck;
		GameStaticVar.playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInitEnd;
	}

	private bool CanOperateOtherFuns(bool p1 = true)
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool num = hostPlayerInfo != null && hostPlayerInfo._0024vKb() == GameStaticVar.gamePlayer._0024qkD();
		if (hostPlayerInfo != null)
		{
			roomInfo?.PlayerState.get_Item(hostPlayerInfo._0024vKb());
		}
		bool flag = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024vKb());
		bool num2 = num || !flag;
		if (!num2 & p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomTip14);
		}
		return num2;
	}
}
