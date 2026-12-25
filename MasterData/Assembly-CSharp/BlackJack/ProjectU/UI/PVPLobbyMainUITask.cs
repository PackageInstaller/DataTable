using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyMainUITask(string p1) : UITask(typeof(PVPLobbyMainUITask).Name)
{
	private PVPLobbyMainUICtrl m_mainCtrl;

	private DateTime m_lastTime = DateTime.MinValue;

	private DateTime m_lastAutoRefeashTime = DateTime.MinValue;

	private List<PVPLobbyRoomBaseInfo> m_roomInfoList;

	private List<PVPLobbyRoomBaseInfo> m_curShowRoomList = new List<PVPLobbyRoomBaseInfo>();

	private List<int> m_refreshRoomIdList = new List<int>();

	private HashSet<RoomFilteType> m_roomFilteSet = new HashSet<RoomFilteType>
	{
		RoomFilteType.ZhuLu,
		RoomFilteType.QunXiong
	};

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LiuHuoPrefab_ABS/LiuHuoJianLiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyMainUICtrl"),
			m_ctrlName = "PVPLobbyMainUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PVPLobbyMainUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		EquipSeparatorWrapper.SendEnterEquipSeparator(PVPLobbyBuildTeamUtils.ESType());
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(PVPLobbyMainUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is PVPLobbyMainUITask result))
		{
			Debug.LogError("start PVPLobbyMainUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PVPLobbyMainUITask).Name, p2: false) is PVPLobbyMainUITask pVPLobbyMainUITask)
		{
			pVPLobbyMainUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
		m_lastAutoRefeashTime = DateTime.Now;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
			m_mainCtrl.EventOnReportBtnClick -= OnReportBtnClick;
			m_mainCtrl.EventOnTeamBtnClick -= OnTeamBtnClick;
			m_mainCtrl.EventOnJoinPrivateRoomBtnClick -= OnJoinPrivateRoomBtnClick;
			m_mainCtrl.EventOnCreateRoomBtnClick -= OnCreateRoomBtnClick;
			m_mainCtrl.EventOnFilteRoomBtnClick -= OnFilteRoomBtnClick;
			m_mainCtrl.EventOnRefreshRoomBtnClick -= OnRefreshBtnClick;
			m_mainCtrl.EventOnJoinRoomBtnClick -= OnJoinRoomBtnClick;
			m_mainCtrl.EventOnExplainBtnClick -= OnExplainBtnClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!PVPLobbyUtils.IsFuncOpen(p1: false) || DateTime.Now - m_lastAutoRefeashTime < TimeSpan.FromSeconds(PVPLobbyUtils.m_roomAutoRefreshTime))
		{
			return;
		}
		Debug.Log("GetRoomNewInfoLoop Refesh After:" + PVPLobbyUtils.m_roomAutoRefreshTime);
		m_refreshRoomIdList.Clear();
		m_lastAutoRefeashTime = DateTime.Now;
		if (m_roomInfoList == null || m_roomInfoList.Count == 0)
		{
			return;
		}
		foreach (PVPLobbyRoomBaseInfo roomInfo in m_roomInfoList)
		{
			m_refreshRoomIdList.Add(roomInfo.RoomId);
		}
		StartUpdatePipeLine();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		new PVPLobbyRoomQueryReqNetTask(m_refreshRoomIdList, PVPLobbyUtils.AllRoomModeTypes).Send((PVPLobbyRoomQueryReqNetTask p1) =>
		{
			if (p1.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(p1.Result);
			}
			else
			{
				m_roomInfoList = p1.RoomInfoList;
				m_refreshRoomIdList.Clear();
				Debug.Log("PVPLobbyMainUITask PVPLobbyRoomQueryReqNetTask Success");
				UpdateView();
			}
		});
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyMainUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_mainCtrl.EventOnReportBtnClick += OnReportBtnClick;
			m_mainCtrl.EventOnTeamBtnClick += OnTeamBtnClick;
			m_mainCtrl.EventOnJoinPrivateRoomBtnClick += OnJoinPrivateRoomBtnClick;
			m_mainCtrl.EventOnCreateRoomBtnClick += OnCreateRoomBtnClick;
			m_mainCtrl.EventOnFilteRoomBtnClick += OnFilteRoomBtnClick;
			m_mainCtrl.EventOnRefreshRoomBtnClick += OnRefreshBtnClick;
			m_mainCtrl.EventOnJoinRoomBtnClick += OnJoinRoomBtnClick;
			m_mainCtrl.EventOnExplainBtnClick += OnExplainBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("PVPLobbyMainUITask UpdateView m_mainCtrl = null");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
		FilteRoomInfo();
		m_mainCtrl.UpdateView(m_curShowRoomList, m_roomFilteSet);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnReportBtnClick()
	{
		if (PVPLobbyUtils.IsFuncOpen())
		{
			PVPLobbyReportPanelUITask.StartUITask();
		}
	}

	private void OnTeamBtnClick()
	{
		if (PVPLobbyUtils.IsFuncOpen())
		{
			PVPLobbyBuildTeamUITask.StartUITask(CurrentIntent);
			Pause();
		}
	}

	private void OnCreateRoomBtnClick()
	{
		PVPLobbyRoomSettingsUITask.StartUITask(CurrentIntent);
	}

	private void OnFilteRoomBtnClick(RoomFilteType p1, bool p2)
	{
		if (p2)
		{
			m_roomFilteSet.Add(p1);
		}
		else if (m_roomFilteSet.Contains(p1) && m_roomFilteSet.Count > 1)
		{
			m_roomFilteSet.Remove(p1);
		}
		UpdateView();
	}

	private void OnRefreshBtnClick()
	{
		if (PVPLobbyUtils.IsFuncOpen())
		{
			if (DateTime.Now - m_lastTime < TimeSpan.FromSeconds(PVPLobbyUtils.m_roomRefreshTime))
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PVPLobbyLobbyRefreshTip.GetString(), PVPLobbyUtils.m_roomRefreshTime));
				return;
			}
			m_lastTime = DateTime.Now;
			m_refreshRoomIdList.Clear();
			StartUpdatePipeLine();
		}
	}

	private void OnJoinRoomBtnClick(int p1)
	{
		if (!PVPLobbyUtils.IsFuncOpen())
		{
			return;
		}
		PVPLobbyRoomBaseInfo pVPLobbyRoomBaseInfo = null;
		foreach (PVPLobbyRoomBaseInfo roomInfo in m_roomInfoList)
		{
			if (roomInfo.RoomId == p1)
			{
				pVPLobbyRoomBaseInfo = roomInfo;
			}
		}
		if (pVPLobbyRoomBaseInfo == null)
		{
			Debug.LogError("PVPLobbyMainUITask Join Room Error Id:" + p1);
			return;
		}
		if (pVPLobbyRoomBaseInfo.InitInfo.RoomType == PVPLobbyRoomType.Private)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyJoinPrivateRoomTip);
			return;
		}
		new PVPLobbyRoomJoinReqNetTask(p1, pVPLobbyRoomBaseInfo._0024UKb()).Send((PVPLobbyRoomJoinReqNetTask pVPLobbyRoomJoinReqNetTask) =>
		{
			if (pVPLobbyRoomJoinReqNetTask.Result != 0)
			{
				if (pVPLobbyRoomJoinReqNetTask.Result == 15606)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyJoinPrivateRoomTip);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(pVPLobbyRoomJoinReqNetTask.Result);
				}
			}
			else
			{
				PVPLobbyRoomUITask.StartUITask(CurrentIntent);
				Pause();
			}
		});
	}

	private void OnJoinPrivateRoomBtnClick()
	{
		PVPLobbyPrivateRoomUITask.StartUITask(CurrentIntent);
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PVPLobby);
	}

	private void FilteRoomInfo()
	{
		if (m_roomInfoList == null)
		{
			return;
		}
		m_curShowRoomList.Clear();
		foreach (PVPLobbyRoomBaseInfo roomInfo in m_roomInfoList)
		{
			if (!roomInfo._0024tKb())
			{
				if (m_roomFilteSet.Contains(RoomFilteType.ZhuLu) && (roomInfo._0024UKb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal || roomInfo._0024UKb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic))
				{
					m_curShowRoomList.Add(roomInfo);
				}
				else if (m_roomFilteSet.Contains(RoomFilteType.QunXiong) && roomInfo._0024UKb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
				{
					m_curShowRoomList.Add(roomInfo);
				}
			}
		}
	}
}
