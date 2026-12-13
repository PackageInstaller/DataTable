using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyMainUITask(string _1) : UITask(typeof(PVPLobbyMainUITask).Name)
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

	public static PVPLobbyMainUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		EquipSeparatorWrapper.SendEnterEquipSeparator(PVPLobbyBuildTeamUtils.ESType());
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PVPLobbyMainUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is PVPLobbyMainUITask result))
		{
			Debug.LogError("start PVPLobbyMainUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PVPLobbyMainUITask).Name, _1: false) is PVPLobbyMainUITask pVPLobbyMainUITask)
		{
			pVPLobbyMainUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_lastAutoRefeashTime = DateTime.Now;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!PVPLobbyUtils.IsFuncOpen(_1: false) || DateTime.Now - m_lastAutoRefeashTime < TimeSpan.FromSeconds(PVPLobbyUtils.m_roomAutoRefreshTime))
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
		new PVPLobbyRoomQueryReqNetTask(m_refreshRoomIdList, PVPLobbyUtils.AllRoomModeTypes).Send((PVPLobbyRoomQueryReqNetTask pVPLobbyRoomQueryReqNetTask) =>
		{
			if (pVPLobbyRoomQueryReqNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(pVPLobbyRoomQueryReqNetTask.Result);
			}
			else
			{
				m_roomInfoList = pVPLobbyRoomQueryReqNetTask.RoomInfoList;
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
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
		FilteRoomInfo();
		m_mainCtrl.UpdateView(m_curShowRoomList, m_roomFilteSet);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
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

	private void OnFilteRoomBtnClick(RoomFilteType _1, bool _1)
	{
		if (_1)
		{
			m_roomFilteSet.Add(_1);
		}
		else if (m_roomFilteSet.Contains(_1) && m_roomFilteSet.Count > 1)
		{
			m_roomFilteSet.Remove(_1);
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

	private void OnJoinRoomBtnClick(int _1)
	{
		if (!PVPLobbyUtils.IsFuncOpen())
		{
			return;
		}
		PVPLobbyRoomBaseInfo pVPLobbyRoomBaseInfo = null;
		foreach (PVPLobbyRoomBaseInfo roomInfo in m_roomInfoList)
		{
			if (roomInfo.RoomId == _1)
			{
				pVPLobbyRoomBaseInfo = roomInfo;
			}
		}
		if (pVPLobbyRoomBaseInfo == null)
		{
			Debug.LogError("PVPLobbyMainUITask Join Room Error Id:" + _1);
			return;
		}
		if (pVPLobbyRoomBaseInfo.InitInfo.RoomType == PVPLobbyRoomType.Private)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyJoinPrivateRoomTip);
			return;
		}
		new PVPLobbyRoomJoinReqNetTask(_1, pVPLobbyRoomBaseInfo._0024Okb()).Send((PVPLobbyRoomJoinReqNetTask pVPLobbyRoomJoinReqNetTask) =>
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
			if (!roomInfo._0024nkb())
			{
				if (m_roomFilteSet.Contains(RoomFilteType.ZhuLu) && (roomInfo._0024Okb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal || roomInfo._0024Okb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic))
				{
					m_curShowRoomList.Add(roomInfo);
				}
				else if (m_roomFilteSet.Contains(RoomFilteType.QunXiong) && roomInfo._0024Okb() == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
				{
					m_curShowRoomList.Add(roomInfo);
				}
			}
		}
	}
}
