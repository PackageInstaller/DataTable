using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRelicDetailUITask(string _1) : UITask(typeof(RelicBattleRelicDetailUITask).Name)
{
	private static string ParamKey_RelicId = "RelicId";

	private int m_relicId;

	private RelicBattleRelicDetailUIController m_mainCtrl;

	private bool m_resetPos;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RelicBattleRelicDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiZhanWeaponPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleRelicDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleRelicDetailUIController"),
			m_ctrlName = "RelicBattleRelicDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RelicBattleRelicDetailUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RelicBattleRelicDetailUITask).Name);
		uIIntentCustom.SetParam(ParamKey_RelicId, _1);
		RelicBattleRelicDetailUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleRelicDetailUITask;
		if (obj == null)
		{
			Debug.LogError("start RelicBattleRelicDetailUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RelicBattleRelicDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_resetPos = false;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_relicId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_resetPos = true;
			m_mainCtrl.SetScrollRectEnable(_1: false);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, delegate
			{
				m_resetPos = false;
				m_mainCtrl.SetScrollRectEnable(_1: true);
			});
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running && m_resetPos && m_mainCtrl != null)
		{
			m_mainCtrl.ResetScrollPos();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleRelicDetailUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_relicId = uIIntentCustom.GetStructParam<int>(ParamKey_RelicId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
