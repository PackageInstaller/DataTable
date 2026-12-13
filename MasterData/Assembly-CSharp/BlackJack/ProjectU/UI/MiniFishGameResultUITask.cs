using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameResultUITask(string _1) : UITask(typeof(MiniFishGameResultUITask).Name)
{
	private List<int> m_fishLst;

	private int m_score;

	private int m_levelId;

	private MiniFishGameResultUIController m_uiCtrller;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "MiniFishGameResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFishPrefab_ABS/SpringFishResultPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MiniFishGameResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MiniFishGameResultUIController"),
			m_ctrlName = "MiniFishGameResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void StartTask(int _1, int _1, List<int> _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MiniFishGameResultUITask).Name);
		uIIntentCustom.SetParam("level", _1);
		uIIntentCustom.SetParam("score", _1);
		uIIntentCustom.SetParam("fish", _1);
		UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_uiCtrller = m_uiCtrlArray[0] as MiniFishGameResultUIController;
		m_uiCtrller.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_uiCtrller.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_uiCtrller.CreateProcess("Show"));
		}
		m_uiCtrller.UpdateView(m_levelId, m_score, m_fishLst);
	}

	private void InitPipeline(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_fishLst = uIIntentCustom.GetClassParam<List<int>>("fish");
			m_score = uIIntentCustom.GetStructParam<int>("score");
			m_levelId = uIIntentCustom.GetStructParam<int>("level");
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_uiCtrller.CreateProcess("Close"), _1: true, delegate
		{
		});
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(MiniFishGameEntranceUITask).Name);
		if (uITaskBase != null)
		{
			UIManager.Instance.ReturnUITask(uITaskBase.CurrentIntent);
			Stop();
		}
		else
		{
			MiniFishGameEntranceUITask.StartUITask(new UIIntent(MiniFishGameEntranceUITask.PrevIntentUITask), 1, delegate
			{
				Stop();
			});
		}
	}
}
