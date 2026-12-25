using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramRewardListUITask : UITask
{
	public const string TaskName = "EightDiagramRewardListUITask";

	private EightDiagramRewardListUIController m_mainUICtrl;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EightDiagramRewardListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/EightDiagramPrefab_ABS/EightDiagramRewardListUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "EightDiagramRewardListUIController",
			m_attachPath = "./",
			m_attachLayerName = "EightDiagramRewardListUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramRewardListUIController")
		}
	};

	public EightDiagramRewardListUITask(string p1)
		: base("EightDiagramRewardListUITask")
	{
	}

	public static EightDiagramRewardListUITask StartUITask(UIIntent p1 = null, Action p2 = null, Action<bool> p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, "EightDiagramRewardListUITask");
		if (!(UIManager.Instance.StartUITask(p4, p2: true) is EightDiagramRewardListUITask result))
		{
			Debug.LogError("start EightDiagramRewardListUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_uiCtrlArray[0] != null)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as EightDiagramRewardListUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_closeBGButton", OnCloseBtnClicked);
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
			m_mainUICtrl.SetButtonClickListener("m_closeBGButton", null);
		}
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
