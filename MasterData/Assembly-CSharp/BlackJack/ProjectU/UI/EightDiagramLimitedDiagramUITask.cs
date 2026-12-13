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

	public EightDiagramLimitedDiagramUITask(string _1)
		: base("EightDiagramLimitedDiagramUITask")
	{
	}

	public static EightDiagramLimitedDiagramUITask StartUITask(UIIntent _1 = null, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "EightDiagramLimitedDiagramUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is EightDiagramLimitedDiagramUITask result))
		{
			Debug.LogError("start EightDiagramLimitedDiagramUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnResume(_1, _1);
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
		List<int>  = new List<int>();
		EightDiagramUtils.GetAllUsedAssistLst(ref );
		m_mainUICtrl.UpdateView(new List<int>());
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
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

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}
}
