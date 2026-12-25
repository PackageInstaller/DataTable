using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomForbidAddUITask(string p1) : UITask(p1)
{
	private Action<List<int>> EventOnCallBack;

	private PVPLobbyRoomForbidAddUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyRoomForbidAddUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LiuHuoPrefab_ABS/LiuHuoSearchHeroUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyRoomForbidAddUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyRoomForbidAddUIController"),
			m_ctrlName = "PVPLobbyRoomForbidAddUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action<List<int>> p1 = null)
	{
		UIIntentCustom p2 = new UIIntentCustom(typeof(PVPLobbyRoomForbidAddUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2) is PVPLobbyRoomForbidAddUITask pVPLobbyRoomForbidAddUITask))
		{
			Debug.LogError("start PVPLobbyRoomForbidAddUITask error! ");
		}
		else
		{
			pVPLobbyRoomForbidAddUITask.EventOnCallBack = p1;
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyRoomForbidAddUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.UpdateInfo(flag);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		EventOnCallBack = null;
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
	{
		if (EventOnCallBack != null)
		{
			Action<List<int>> eventOnCallBack = EventOnCallBack;
			EventOnCallBack = null;
			eventOnCallBack(m_mainCtrl.m_heroIds);
		}
		OnCloseBtnClick(null);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
	}
}
