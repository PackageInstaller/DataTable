using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAtlasUITask(string p1) : UITask(typeof(MiniFishGameAtlasUITask).Name)
{
	private MiniFishGameAtlasUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MiniFishGameAtlasUITaskUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFishPrefab_ABS/SpringFishShowPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MiniFishGameAtlasUITaskUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MiniFishGameAtlasUIController"),
			m_ctrlName = "MiniFishGameAtlasUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MiniFishGameAtlasUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(MiniFishGameAtlasUITask).Name);
		MiniFishGameAtlasUITask obj = UIManager.Instance.StartUITask(p2) as MiniFishGameAtlasUITask;
		if (obj == null)
		{
			Debug.LogError("start MiniFishGameAtlasUITask failed.");
		}
		return obj;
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as MiniFishGameAtlasUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_tujianBtn", OnAtlasBtnClick);
		m_mainCtrl.SetButtonClickListener("m_recordBtn", OnRecordBtnClick);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(1);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateProcess("Show1"));
			PlayUIProcess(m_mainCtrl.CreateProcess(1));
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnAtlasBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess(1));
		m_mainCtrl.UpdateView(1);
	}

	private void OnRecordBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess(2));
		m_mainCtrl.UpdateView(2);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
