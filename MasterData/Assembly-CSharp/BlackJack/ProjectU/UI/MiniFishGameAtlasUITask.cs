using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAtlasUITask(string _1) : UITask(typeof(MiniFishGameAtlasUITask).Name)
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

	public static MiniFishGameAtlasUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MiniFishGameAtlasUITask).Name);
		MiniFishGameAtlasUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as MiniFishGameAtlasUITask;
		if (obj == null)
		{
			Debug.LogError("start MiniFishGameAtlasUITask failed.");
		}
		return obj;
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess("Close"), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnAtlasBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess(1));
		m_mainCtrl.UpdateView(1);
	}

	private void OnRecordBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateProcess(2));
		m_mainCtrl.UpdateView(2);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
