using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyPrivateRoomUITask(string p1) : UITask(typeof(PVPLobbyPrivateRoomUITask).Name)
{
	private const string m_lobbyIntentKey = "m_lobbyIntent";

	public UIIntent m_lobbyIntent;

	private PVPLobbyPrivateRoomUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyPrivateRoomUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LiuHuoPrefab_ABS/LiuHuGoSiMiUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyPrivateRoomUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyPrivateRoomUICtrl"),
			m_ctrlName = "PVPLobbyPrivateRoomUICtrl"
		}
	};

	public string GetRoomId => m_mainCtrl.m_idInput.text;

	public string GetRoomPwd => m_mainCtrl.m_pwdInput.text;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PVPLobbyPrivateRoomUITask StartUITask(UIIntent p1 = null, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PVPLobbyPrivateRoomUITask).Name);
		uIIntentCustom.SetParam("m_lobbyIntent", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, p2) is PVPLobbyPrivateRoomUITask result))
		{
			Debug.LogError("start PVPLobbyPrivateRoomUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PVPLobbyPrivateRoomUITask).Name, p2: false) is PVPLobbyPrivateRoomUITask pVPLobbyPrivateRoomUITask)
		{
			pVPLobbyPrivateRoomUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_lobbyIntent = uIIntentCustom.GetClassParam<UIIntent>("m_lobbyIntent");
		}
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
			m_mainCtrl.EventOnConfirmBtnClick -= OnJoinPrivateRoomBtnClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
		m_mainCtrl.ClearInputFile();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnTick()
	{
		base.OnTick();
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyPrivateRoomUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_mainCtrl.EventOnConfirmBtnClick += OnJoinPrivateRoomBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("PVPLobbyPrivateRoomUITask UpdateView m_mainCtrl = null");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}

	private void OnJoinPrivateRoomBtnClick()
	{
		if (int.TryParse(GetRoomId, out var roomId))
		{
			List<int> list = new List<int>();
			list.Add(roomId);
			new PVPLobbyRoomQueryReqNetTask(list, PVPLobbyUtils.AllRoomModeTypes).Send((PVPLobbyRoomQueryReqNetTask p1) =>
			{
				if (p1.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(p1.Result);
				}
				else if (p1.RoomInfoList != null && p1.RoomInfoList.Count > 0)
				{
					SendJoinPrivateRoomReq(p1.RoomInfoList.get_Item(0)._0024UKb(), roomId, GetRoomPwd);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomNotExist);
				}
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomNotExist);
		}
	}

	private void SendJoinPrivateRoomReq(PVPLobbyBattleModeType p1, int p2, string p3)
	{
		new PVPLobbyRoomJoinReqNetTask(p2, p1, p3).Send((PVPLobbyRoomJoinReqNetTask pVPLobbyRoomJoinReqNetTask) =>
		{
			if (pVPLobbyRoomJoinReqNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(pVPLobbyRoomJoinReqNetTask.Result);
			}
			else
			{
				PVPLobbyRoomUITask.StartUITask(m_lobbyIntent);
				Pause();
			}
		});
	}
}
