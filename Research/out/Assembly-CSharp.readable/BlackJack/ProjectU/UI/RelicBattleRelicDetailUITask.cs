using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRelicDetailUITask(string p1) : UITask(typeof(RelicBattleRelicDetailUITask).Name)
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

	public static RelicBattleRelicDetailUITask StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(RelicBattleRelicDetailUITask).Name);
		uIIntentCustom.SetParam(ParamKey_RelicId, p1);
		RelicBattleRelicDetailUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleRelicDetailUITask;
		if (obj == null)
		{
			Debug.LogError("start RelicBattleRelicDetailUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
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
			m_mainCtrl.SetScrollRectEnable(p1: false);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_resetPos = false;
				m_mainCtrl.SetScrollRectEnable(p1: true);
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

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("RelicBattleRelicDetailUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
