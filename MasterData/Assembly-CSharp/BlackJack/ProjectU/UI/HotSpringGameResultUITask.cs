using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameResultUITask(string _1) : UITask("HotSpringGameResultUITask")
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringGameResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025ResultUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "HotSpringGameResultUIController",
			m_attachPath = "./",
			m_attachLayerName = "HotSpringGameResultUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HotSpringGameResultUIController")
		}
	};

	public const string TaskName = "HotSpringGameResultUITask";

	public const string ParamKey4LevelID = "LevelID";

	public const string ParamKey4OnClose = "ParamKey4OnClose";

	public const string ParamKey4HotSpringGameStatisticInfo = "HotSpringGameStatisticInfo";

	private HotSpringGameResultUIController m_mainUICtrl;

	private int m_levelID;

	private HotSpringGameStatisticInfo m_statisticInfo;

	private Action m_onClose;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringGameResultUITask StartUITask(int _1, HotSpringGameStatisticInfo _1, UIIntent _1 = null, Action _1 = null, Action<bool> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "HotSpringGameResultUITask");
		uIIntentReturnable.SetParam("HotSpringGameStatisticInfo", _1);
		uIIntentReturnable.SetParam("LevelID", _1);
		uIIntentReturnable.SetParam("ParamKey4OnClose", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) is HotSpringGameResultUITask result))
		{
			Debug.LogError("start HotSpringGameResultUITask failure");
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
			m_mainUICtrl = m_uiCtrlArray[0] as HotSpringGameResultUIController;
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess(), _1: true, delegate
			{
				m_mainUICtrl.PlayHeroItemFirstShowAnim();
			});
		}
		m_mainUICtrl.UpdateView(m_levelID, m_statisticInfo);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelID = uIIntentCustom.GetStructParam<int>("LevelID");
			m_statisticInfo = uIIntentCustom.GetClassParam<HotSpringGameStatisticInfo>("HotSpringGameStatisticInfo");
			m_onClose = uIIntentCustom.GetClassParam<Action>("ParamKey4OnClose");
		}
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
			if (m_onClose != null)
			{
				m_onClose();
			}
		});
	}
}
