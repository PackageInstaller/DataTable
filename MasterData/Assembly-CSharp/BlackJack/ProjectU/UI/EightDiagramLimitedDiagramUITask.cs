using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramLimitedDiagramUITask : UITask
{
	public const string TaskName = "EightDiagramLimitedDiagramUITask";

	private EightDiagramLimitedDiagramUIController m_mainUICtrl;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EightDiagramLimitedDiagramUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/EightDiagramPrefab_ABS/EightDiagramLimitBattleAssistUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "EightDiagramLimitedDiagramUIController",
			m_attachPath = "./",
			m_attachLayerName = "EightDiagramLimitedDiagramUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramLimitedDiagramUIController")
		}
	};

	public EightDiagramLimitedDiagramUITask(string p1)
		: base("EightDiagramLimitedDiagramUITask")
	{
	}

	public static EightDiagramLimitedDiagramUITask StartUITask(UIIntent p1 = null, Action p2 = null, Action<bool> p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, "EightDiagramLimitedDiagramUITask");
		if (!(UIManager.Instance.StartUITask(p4, p2: true) is EightDiagramLimitedDiagramUITask result))
		{
			Debug.LogError("start EightDiagramLimitedDiagramUITask failure");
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
			m_mainUICtrl = m_uiCtrlArray[0] as EightDiagramLimitedDiagramUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		List<int> p = new List<int>();
		EightDiagramUtils.GetAllUsedAssistLst(ref p);
		m_mainUICtrl.UpdateView(new List<int>(p));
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
