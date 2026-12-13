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

public class PVPLobbyRoomUITask(string _1) : UITask(_1)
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

	public static PVPLobbyRoomUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			return null;
		}
		return StartTaskInternal(_1, _1);
	}

	private static PVPLobbyRoomUITask StartTaskInternal(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PVPLobbyRoomUITask).Name);
		PVPLobbyRoomUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as PVPLobbyRoomUITask;
		if (obj == null)
		{
			Debug.LogError("start PVPLobbyRoomUITask error! ");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			UpdateMessageBoxHints();
		}
		m_mainCtrl.UpdateChatInfo(GameStaticVar.gamePlayer._0024bzd(PVPLobbyRoomUtil.GetRoomId()), 0, flag);
		m_mainCtrl.UpdateRoomInfo(m_guestReadyTime.Value);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		if (PVPLobbyRoomUtil.HaveRoom())
		{
			MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomQuit.GetString(), SendQuitAndPause, null, MessageBoxType.Normal, _1: true);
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
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (!PVPLobbyUtils.IsFuncOpen())
			{
				UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
				UIIntent uIIntent = ((uIIntentReturnable.PrevTaskIntent is UIIntentReturnable uIIntentReturnable2) ? uIIntentReturnable2.PrevTaskIntent : uIIntentReturnable.PrevTaskIntent);
				UIManager.Instance.ReturnUITask(uIIntent);
			}
			else
			{
				ReturnPrevUITask();
			}
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PVPLobby);
	}

	private void OnChangeRoomSettingBtnClick(UIControllerBase _1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			OnCloseBtnClick(null);
			return;
		}
		PVPLobbyRoomUtil.GetRoomInfo();
		PVPLobbyRoomSettingsUITask.StartUITask(m_currIntent);
	}

	private void OnChangeMapClick(UIControllerBase _1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			OnCloseBtnClick(null);
			return;
		}
		PVPLobbyRoomUtil.GetRoomInfo();
		PVPLobbyRoomSettingsUITask.StartUITask(m_currIntent, PVPLobbyettingsType.Map);
	}

	private void OnStartBattleBtnClick(UIControllerBase _1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			OnCloseBtnClick(null);
			return;
		}
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool isHost = hostPlayerInfo != null && hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		bool isGuestReady = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024pkb());
		Action action = () =>
		{
			bool flag = isHost || !isGuestReady;
			int _2 = 0;
			if (!GameStaticVar.gamePlayer._0024sCe(roomInfo.RoomId, flag, out var _, out _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else
			{
				new SendPVPLobbyRoomReadyReqNetTask(roomInfo.RoomId, flag).Send((SendPVPLobbyRoomReadyReqNetTask sendPVPLobbyRoomReadyReqNetTask) =>
				{
					if (sendPVPLobbyRoomReadyReqNetTask.Result != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(sendPVPLobbyRoomReadyReqNetTask.Result);
					}
					UpdateRoomImp(false, true);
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
				}, null, MessageBoxType.Normal, _1: true);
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

	private void OnEquipBtnClick(UIControllerBase _1)
	{
		if (!PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			OnCloseBtnClick(null);
		}
		else
		{
			if (!CanOperateOtherFuns())
			{
				return;
			}
			PVPLobbyBattleModeType pVPLobbyBattleModeType = PVPLobbyRoomUtil.GetRoomInfo().InitInfo._0024ikb();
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
			PeakArenaBuildTeamUIController.TeamType teamType = (PeakArenaBuildTeamUIController.TeamType)num;
			PVPLobbyBuildTeamUITask.StartUITask(m_currIntent, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			}, _1: true, teamType);
		}
	}

	private void OnForbidHeroBtnClick(UIControllerBase _1)
	{
		PVPLobbyRoomForbidUITask.StartUITask();
	}

	private void OnSendButtonClick(UIControllerBase _1)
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

	private void OnGuestBtnClick(UIControllerBase _1)
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool num = hostPlayerInfo != null && hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		if (guestInfo != null && roomInfo != null)
		{
			roomInfo.PlayerState.get_Item(guestInfo._0024pkb());
		}
		if (!num || guestInfo == null)
		{
			return;
		}
		Action action = () =>
		{
			new SendPVPLobbyRoomKickOffReqNetTask(roomInfo.RoomId, guestInfo._0024pkb()).Send((SendPVPLobbyRoomKickOffReqNetTask sendPVPLobbyRoomKickOffReqNetTask) =>
			{
				if (sendPVPLobbyRoomKickOffReqNetTask.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(sendPVPLobbyRoomKickOffReqNetTask.Result);
				}
				UpdateRoomImp(false, true);
			});
		};
		MessageBox.Show(StringTableId.StringTableId_PVPLobbyRoomTip2.GetString(), () =>
		{
			action();
		}, null, MessageBoxType.Normal, _1: true);
	}

	private void OnReceivePVPLobbyMsg(int _1, string _1, ChatInfo _1)
	{
		if (State == TaskState.Running)
		{
			bool flag = _1.m_playerInfo != null && _1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024ojD();
			m_mainCtrl.UpdateChatInfo(GameStaticVar.gamePlayer._0024bzd(PVPLobbyRoomUtil.GetRoomId()), 1, flag);
		}
	}

	private void OnRecieveUpdateNtf(PVPLobbyRoomUpdateState _1)
	{
		UpdateRoomImp(true, false);
	}

	private void UpdateRoomImp(bool _1, bool _1)
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool flag = hostPlayerInfo != null && hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		if (hostPlayerInfo != null)
		{
			roomInfo?.PlayerState.get_Item(hostPlayerInfo._0024pkb());
		}
		bool flag2 = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024pkb());
		if (m_guestReadyTime > float.Epsilon && !flag2)
		{
			if (Time.realtimeSinceStartup - m_guestReadyTime > (float)PVPLobbyRoomUtil.SetUpCnf.StartBattleOT)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomTip10, TipWindowUITask.TipType.Loop);
			}
			else if (flag)
			{
				TipWindowUITask.ShowTipWindow(_1 ? StringTableId.StringTableId_PVPLobbyRoomTip12 : StringTableId.StringTableId_PVPLobbyRoomTip11, TipWindowUITask.TipType.Loop);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(_1 ? StringTableId.StringTableId_PVPLobbyRoomTip11 : StringTableId.StringTableId_PVPLobbyRoomTip12, TipWindowUITask.TipType.Loop);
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
		if (!_1)
		{
			UpdateMessageBoxHints();
		}
		m_mainCtrl.UpdateRoomInfo(m_guestReadyTime.Value);
	}

	private void OnPVPLobbyRoomModifyAck(int _1)
	{
		if (_1 == 0)
		{
			UpdateRoomImp(false, true);
		}
	}

	private void OnPVPLobbyRoomIgnoreCharAck(int _1)
	{
		if (_1 == 0)
		{
			UpdateRoomImp(false, true);
		}
	}

	private void OnPlayerInitEnd()
	{
		if (State == TaskState.Running && !PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			OnCloseBtnClick(null);
		}
	}

	private void TryApplyForbidChars()
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool num = hostPlayerInfo != null && hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		List<int> forbidChars = LocalUserConfig.Instance.Data.PVPLobbyRoomForbidChars;
		if (!num || forbidChars == null || forbidChars.Count < 1)
		{
			return;
		}
		bool flag = false;
		foreach (int item in forbidChars)
		{
			if (!roomInfo._0024Kkb(item))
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
			new SendPVPLobbyRoomIgnoreCharReqNetTask(roomInfo.RoomId, forbidChars).Send((SendPVPLobbyRoomIgnoreCharReqNetTask sendPVPLobbyRoomIgnoreCharReqNetTask) =>
			{
				if (sendPVPLobbyRoomIgnoreCharReqNetTask.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(sendPVPLobbyRoomIgnoreCharReqNetTask.Result);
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
		bool flag = hostPlayerInfo != null && hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		if (!m_lastRoomId.HasValue || !flag)
		{
			UpdateLastRoomInfo();
			return;
		}
		if (roomInfo != null && roomInfo.RoomId == m_lastRoomId.Value && m_lastRoomHostUserId != GameStaticVar.gamePlayer._0024ojD())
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
			m_lastRoomHostUserId = hostPlayerInfo._0024pkb();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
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

	private bool CanOperateOtherFuns(bool _1 = true)
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = PVPLobbyRoomUtil.GetHostPlayerInfo();
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		PVPLobbyRoomBaseInfo roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
		bool num = hostPlayerInfo != null && hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		if (hostPlayerInfo != null)
		{
			roomInfo?.PlayerState.get_Item(hostPlayerInfo._0024pkb());
		}
		bool flag = guestPlayerInfo != null && roomInfo != null && roomInfo.PlayerState.get_Item(guestPlayerInfo._0024pkb());
		bool num2 = num || !flag;
		if (!num2 & _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomTip14);
		}
		return num2;
	}
}
