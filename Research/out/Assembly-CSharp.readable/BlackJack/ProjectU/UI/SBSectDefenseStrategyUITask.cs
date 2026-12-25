using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectDefenseStrategyUITask(string p1) : UITask(typeof(SBSectDefenseStrategyUITask).Name)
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

	public static SBSectDefenseStrategyUITask StartUITaskOutOfBattle(int p1, int p2, UIIntent p3 = null, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(SBSectDefenseStrategyUITask).Name);
		uIIntentReturnable.SetParam("readOnly", true);
		uIIntentReturnable.SetParam("cityLevelInfoId", p1);
		uIIntentReturnable.SetParam("selectedStrategyId", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as SBSectDefenseStrategyUITask;
	}

	public static SBSectDefenseStrategyUITask StartUITaskInBattle(int p1, int p2, UIIntent p3 = null, Action p4 = null, Action<int> p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(SBSectDefenseStrategyUITask).Name);
		uIIntentReturnable.SetParam("readOnly", false);
		uIIntentReturnable.SetParam("cityLevelInfoId", p1);
		uIIntentReturnable.SetParam("selectedStrategyId", p2);
		uIIntentReturnable.SetParam("onStrategyChanged", p5);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as SBSectDefenseStrategyUITask;
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_isReadOnly = p1.GetStructParam<bool>("readOnly");
		OnStrategyChanged = p1.GetClassParam<Action<int>>("onStrategyChanged");
		m_cityLevelInfoId = p1.GetStructParam<int>("cityLevelInfoId");
		m_selectedStrategyId = p1.GetStructParam<int>("selectedStrategyId");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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
			PlayUIProcess(m_mainUIController.ShowMainUI(p1: true));
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		OnCloseInternal();
		PlayUIProcess(m_mainUIController.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnStrategyItemClick(DefenseStrategyItemUICtrl p1)
	{
		if (p1.StrategyInfo == null)
		{
			return;
		}
		Debug.Log($"OnStrategyItemClick id:{p1.StrategyInfo.m_strategyId.ToString()}");
		if (!m_isReadOnly && m_selectedStrategyId != p1.StrategyInfo.m_strategyId)
		{
			if (!p1.IsUnlock)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectStrategyIsLockedTip);
				return;
			}
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectStrategyInUseTip);
			m_selectedStrategyId = p1.StrategyInfo.m_strategyId;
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
