using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomForbidUITask(string p1) : UITask(p1)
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

	public static void StartUITask(Action p1 = null)
	{
		if (PVPLobbyRoomUtil.HaveRoom(p1: true))
		{
			StartTaskInternal(p1);
		}
	}

	private static void StartTaskInternal(Action p1 = null)
	{
		UIIntentCustom p2 = new UIIntentCustom(typeof(PVPLobbyRoomForbidUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2, p2: true, p3: false, p1) is PVPLobbyRoomForbidUITask))
		{
			Debug.LogError("start PVPLobbyRoomForbidUITask error! ");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
		m_heroIds.Clear();
		m_heroIds.AddRange(gSPVPLobbyInfo.CurRoomInfo._0024rKb());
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.UpdateInfo(m_heroIds, flag);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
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
		PVPLobbyRoomForbidAddUITask.StartUITask((List<int> p1) =>
		{
			foreach (int item in p1)
			{
				if (!m_heroIds.Contains(item))
				{
					m_heroIds.Add(item);
				}
			}
			m_mainCtrl.UpdateInfo(m_heroIds, p2: false);
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
	}
}
