using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomForbidUITask(string _1) : UITask(_1)
{
	private List<int> m_heroIds = new List<int>();

	private PVPLobbyRoomForbidUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyRoomForbidUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LiuHuoPrefab_ABS/LiuHuoHeroForbiddenUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyRoomForbidUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyRoomForbidUIController"),
			m_ctrlName = "PVPLobbyRoomForbidUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action _1 = null)
	{
		if (PVPLobbyRoomUtil.HaveRoom(_1: true))
		{
			StartTaskInternal(_1);
		}
	}

	private static void StartTaskInternal(Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PVPLobbyRoomForbidUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is PVPLobbyRoomForbidUITask))
		{
			Debug.LogError("start PVPLobbyRoomForbidUITask error! ");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024MCe();
		m_heroIds.Clear();
		m_heroIds.AddRange(gSPVPLobbyInfo.CurRoomInfo._0024lkb());
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyRoomForbidUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_cancelBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
		m_mainCtrl.EventOnHeroAdd = OnOpenSearchHeroUITask;
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
		}
		m_mainCtrl.UpdateInfo(m_heroIds, flag);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		if (!PVPLobbyRoomUtil.IsHost())
		{
			OnCloseBtnClick(null);
			return;
		}
		ConfigDataPVPLobbySetupInfo setUpCnf = PVPLobbyRoomUtil.SetUpCnf;
		if (m_heroIds.Count > setUpCnf.IgnoreCharMax)
		{
			CommonUtility.ShowErrorCodeStringInfo(15617);
			return;
		}
		new SendPVPLobbyRoomIgnoreCharReqNetTask(PVPLobbyRoomUtil.GetRoomInfo().RoomId, m_heroIds).Send((SendPVPLobbyRoomIgnoreCharReqNetTask sendPVPLobbyRoomIgnoreCharReqNetTask) =>
		{
			if (sendPVPLobbyRoomIgnoreCharReqNetTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sendPVPLobbyRoomIgnoreCharReqNetTask.Result);
			}
			else
			{
				LocalUserConfig.Instance.SavePVPLobbyRoomForbidChars(m_heroIds);
				OnCloseBtnClick(null);
			}
		});
	}

	private void OnOpenSearchHeroUITask()
	{
		PVPLobbyRoomForbidAddUITask.StartUITask((List<int> list) =>
		{
			foreach (int item in list)
			{
				if (!m_heroIds.Contains(item))
				{
					m_heroIds.Add(item);
				}
			}
			m_mainCtrl.UpdateInfo(m_heroIds, _1: false);
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
	}
}
