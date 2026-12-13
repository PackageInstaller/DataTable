using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectDefenseStrategyUITask(string _1) : UITask(typeof(SBSectDefenseStrategyUITask).Name)
{
	private bool m_isReadOnly;

	private int m_cityLevelInfoId;

	private Action<int> OnStrategyChanged;

	private int m_selectedStrategyId;

	private SBSectDefenseStrategyUIController m_mainUIController;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectDefenseStrategyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastBattleDefensiveStrategyUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectDefenseStrategyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectDefenseStrategyUIController"),
			m_ctrlName = "SBSectDefenseStrategyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectDefenseStrategyUITask StartUITaskOutOfBattle(int _1, int _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectDefenseStrategyUITask).Name);
		uIIntentReturnable.SetParam("readOnly", true);
		uIIntentReturnable.SetParam("cityLevelInfoId", _1);
		uIIntentReturnable.SetParam("selectedStrategyId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as SBSectDefenseStrategyUITask;
	}

	public static SBSectDefenseStrategyUITask StartUITaskInBattle(int _1, int _1, UIIntent _1 = null, Action _1 = null, Action<int> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectDefenseStrategyUITask).Name);
		uIIntentReturnable.SetParam("readOnly", false);
		uIIntentReturnable.SetParam("cityLevelInfoId", _1);
		uIIntentReturnable.SetParam("selectedStrategyId", _1);
		uIIntentReturnable.SetParam("onStrategyChanged", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as SBSectDefenseStrategyUITask;
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_isReadOnly = _1.GetStructParam<bool>("readOnly");
		OnStrategyChanged = _1.GetClassParam<Action<int>>("onStrategyChanged");
		m_cityLevelInfoId = _1.GetStructParam<int>("cityLevelInfoId");
		m_selectedStrategyId = _1.GetStructParam<int>("selectedStrategyId");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUIController = m_uiCtrlArray[0] as SBSectDefenseStrategyUIController;
		}
		if (m_mainUIController != null)
		{
			m_mainUIController.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainUIController.EventOnStrategyItemSelect += OnStrategyItemClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainUIController.Init(m_isReadOnly, m_cityLevelInfoId);
			m_mainUIController.RefreshUI(m_selectedStrategyId);
			PlayUIProcess(m_mainUIController.ShowMainUI(_1: true));
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		OnCloseInternal();
		PlayUIProcess(m_mainUIController.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnStrategyItemClick(DefenseStrategyItemUICtrl _1)
	{
		if (_1.StrategyInfo == null)
		{
			return;
		}
		Debug.Log($"OnStrategyItemClick id:{_1.StrategyInfo.m_strategyId.ToString()}");
		if (!m_isReadOnly && m_selectedStrategyId != _1.StrategyInfo.m_strategyId)
		{
			if (!_1.IsUnlock)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectStrategyIsLockedTip);
				return;
			}
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectStrategyInUseTip);
			m_selectedStrategyId = _1.StrategyInfo.m_strategyId;
			m_mainUIController.RefreshUI(m_selectedStrategyId);
		}
	}

	private void OnCloseInternal()
	{
		if (!m_isReadOnly && OnStrategyChanged != null)
		{
			OnStrategyChanged(m_selectedStrategyId);
		}
	}
}
