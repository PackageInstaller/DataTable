using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalGrowUITask : UITask
{
	public struct PlateInfo
	{
		public long selectCrystalInstanceId;

		public int plateIndex;

		public void CheckValid()
		{
			SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024ude().GetValueSafely(plateIndex);
			if (valueSafely == null || !valueSafely.SlotCrystalIdList.Contains(selectCrystalInstanceId))
			{
				plateIndex = -1;
			}
		}
	}

	private const string s_keySelectTab = "UITab";

	private const string s_keySelectCrystalId = "CrystalId";

	private const string s_keyCloseAction = "CloseAction";

	private const string s_keyPlateIndex = "PlateIndex";

	private HuanShouCrystalGrowUITab m_initUITab;

	private Action m_closeAction;

	private PlateInfo m_showPlateInfo;

	private SBSectHuanShouCrystalInstance m_currCrystal;

	private HuanShouCrystalGrowUIController m_mainCtrl;

	private HuanShouCrystalStrengthenUIController m_strengthenCtrl;

	private HuanShouCrystalSmeltUIController m_smeltCtrl;

	private HuanShouCrystalGrowBagUIController m_bagCtrl;

	private HuanShouCrystalFilterPanel m_filterCtrl;

	private HuanShouCrystalBagSorter m_sorter = new HuanShouCrystalBagSorter();

	private List<SBSectHuanShouCrystalInstance> m_allCrystals = new List<SBSectHuanShouCrystalInstance>();

	private List<SBSectHuanShouCrystalInstance> m_showCrystals = new List<SBSectHuanShouCrystalInstance>();

	private List<SBSectHuanShouCrystalInstance> m_chooseDecomposeCrystals = new List<SBSectHuanShouCrystalInstance>();

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouCrystalGrowUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouGrowPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalGrowUI",
			m_attachPath = "./",
			m_ctrlName = "HuanShouCrystalGrowUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalGrowUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalGrowUI",
			m_attachPath = "./Root/QiangHua_and_JinHua",
			m_ctrlName = "HuanShouCrystalStrengthenUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalStrengthenUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalGrowUI",
			m_attachPath = "./Root/RongLian",
			m_ctrlName = "HuanShouCrystalSmeltUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalSmeltUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalGrowUI",
			m_attachPath = "./Root/LeftGroup/Panel1",
			m_ctrlName = "HuanShouCrystalGrowBagUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalGrowBagUIController")
		}
	};

	public HuanShouCrystalGrowUITab currUITab
	{
		get
		{
			if (!(m_mainCtrl != null))
			{
				return m_initUITab;
			}
			return m_mainCtrl.currUITab;
		}
	}

	public long currCrystalInstanceId
	{
		get
		{
			if (m_currCrystal == null)
			{
				return 0L;
			}
			return m_currCrystal._0024gme();
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouCrystalGrowUITask StartTask(UIIntent _1, HuanShouCrystalGrowUITab _1, long _1 = 0L, int _1 = -1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HuanShouCrystalGrowUITask).Name);
		uIIntentReturnable.SetParam("UITab", _1);
		uIIntentReturnable.SetParam("CrystalId", _1);
		uIIntentReturnable.SetParam("PlateIndex", _1);
		HuanShouCrystalGrowUITask huanShouCrystalGrowUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as HuanShouCrystalGrowUITask;
		if (huanShouCrystalGrowUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(HuanShouCrystalGrowUITask).Name);
		}
		return huanShouCrystalGrowUITask;
	}

	public HuanShouCrystalGrowUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			if (m_currCrystal != null)
			{
				m_currCrystal = m_playerContext.GamePlayer._0024Pde(m_currCrystal._0024gme());
			}
			StartUpdatePipeLine();
		}
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_initUITab = uIIntentCustom.GetStructParam<HuanShouCrystalGrowUITab>("UITab");
			m_closeAction = uIIntentCustom.GetClassParam<Action>("CloseAction");
			long structParam = uIIntentCustom.GetStructParam<long>("CrystalId");
			if (structParam == 0L)
			{
				m_currCrystal = null;
				m_sorter.value = HuanShouCrystalSortType.Default;
				m_sorter.isAscending = false;
				UpdateShowCrystals();
			}
			else
			{
				m_currCrystal = m_playerContext.GamePlayer._0024Pde(structParam);
			}
			m_showPlateInfo.selectCrystalInstanceId = structParam;
			m_showPlateInfo.plateIndex = uIIntentCustom.GetStructParam<int>("PlateIndex");
			m_showPlateInfo.CheckValid();
		}
		else
		{
			m_initUITab = HuanShouCrystalGrowUITab.Strengthen;
			m_closeAction = null;
			m_currCrystal = null;
			m_showPlateInfo.selectCrystalInstanceId = 0L;
			m_showPlateInfo.plateIndex = -1;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024kOd(OnBagItemChange, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024kOd(OnBagItemChange, ItemType.ItemType_Currency, 0);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024KOd(OnBagItemChange, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024KOd(OnBagItemChange, ItemType.ItemType_Currency, 0);
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as HuanShouCrystalGrowUIController;
		if ((bool)m_mainCtrl)
		{
			if ((bool)m_mainCtrl.m_crystalCtrl)
			{
				m_mainCtrl.m_crystalCtrl.uiTask = this;
			}
			if ((bool)m_mainCtrl.m_decomposeItemCtrl)
			{
				m_mainCtrl.m_decomposeItemCtrl.uiTask = this;
			}
			m_filterCtrl = m_mainCtrl.m_filterCtrl;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.SetButtonClickListener("m_bagBtn", OnOpenCrystalBagBtnClick);
			m_mainCtrl.EventOnSelectTab += OnEventSelectTab;
			if ((bool)m_mainCtrl.m_decomposeItemCtrl)
			{
				m_mainCtrl.m_decomposeItemCtrl.EventOnClick += OnEventClickDecomposeItem;
			}
		}
		m_strengthenCtrl = m_uiCtrlArray[1] as HuanShouCrystalStrengthenUIController;
		if ((bool)m_strengthenCtrl)
		{
			if ((bool)m_mainCtrl)
			{
				m_strengthenCtrl.m_crystalCtrl = m_mainCtrl.m_crystalCtrl;
			}
			if ((bool)m_mainCtrl)
			{
				m_strengthenCtrl.m_decomposeItemCtrl = m_mainCtrl.m_decomposeItemCtrl;
			}
			m_strengthenCtrl.chooseDecomposeCrystals = m_chooseDecomposeCrystals;
			m_strengthenCtrl.SetButtonClickListener("m_libraryBtn", OnLibraryBtnClick);
			m_strengthenCtrl.EventOnShowItemGetPath += OnEventShowItemGetPath;
			m_strengthenCtrl.EventOnRefreshCrystal += OnEventUIRefreshCrystal;
			m_strengthenCtrl.EventOnDecomposeSuccess += OnEventCrystalDecomposeSuccess;
			m_strengthenCtrl.EventOnEvolveSuccess += OnEventCrystalEvolveSuccess;
			m_strengthenCtrl.EventOnStrengthenSuccess += OnEventCrystalStrengthenSuccess;
		}
		m_smeltCtrl = m_uiCtrlArray[2] as HuanShouCrystalSmeltUIController;
		if ((bool)m_smeltCtrl)
		{
			if ((bool)m_mainCtrl)
			{
				m_smeltCtrl.m_crystalCtrl = m_mainCtrl.m_crystalCtrl;
			}
			m_smeltCtrl.SetButtonClickListener("m_libraryBtn", OnLibraryBtnClick);
			m_smeltCtrl.EventOnShowItemGetPath += OnEventShowItemGetPath;
			m_smeltCtrl.EventOnRefreshCrystal += OnEventUIRefreshCrystal;
		}
		m_bagCtrl = m_uiCtrlArray[3] as HuanShouCrystalGrowBagUIController;
		if ((bool)m_bagCtrl)
		{
			m_bagCtrl.SetButtonClickListener("m_bagBtn", OnBagCloseBtnClick);
			m_bagCtrl.SetButtonClickListener("m_filterBtn", OnFilterBtnClick);
			m_bagCtrl.SetButtonClickListener("m_sortBtn", OnSortBtnClick);
			m_bagCtrl.chooseDecomposeCrystals = m_chooseDecomposeCrystals;
			m_bagCtrl.EventOnSelectBagCrystal += OnEventSelectBagCrystal;
			m_bagCtrl.EventOnShowCrystalGetWay += OnEventBagAddShowGetWay;
			m_bagCtrl.SetActiveSafely(_1: false);
		}
		if ((bool)m_filterCtrl)
		{
			m_filterCtrl.SetActiveSafely(_1: false);
			m_filterCtrl.InitSortAndFilter(0, 0, 0, 0, 0);
			m_filterCtrl.SetButtonClickListener("m_closeButton", OnFilterCloseBtnClick);
			HuanShouCrystalFilterPanel filterCtrl = m_filterCtrl;
			filterCtrl.ActionOnCirform = (Action)Delegate.Combine(filterCtrl.ActionOnCirform, new Action(OnEventUpdateShowCrystals));
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnSelectTab -= OnEventSelectTab;
			if ((bool)m_mainCtrl.m_decomposeItemCtrl)
			{
				m_mainCtrl.m_decomposeItemCtrl.EventOnClick -= OnEventClickDecomposeItem;
			}
		}
		if ((bool)m_strengthenCtrl)
		{
			m_strengthenCtrl.EventOnShowItemGetPath -= OnEventShowItemGetPath;
			m_strengthenCtrl.EventOnRefreshCrystal -= OnEventUIRefreshCrystal;
			m_strengthenCtrl.EventOnDecomposeSuccess -= OnEventCrystalDecomposeSuccess;
			m_strengthenCtrl.EventOnEvolveSuccess -= OnEventCrystalEvolveSuccess;
			m_strengthenCtrl.EventOnStrengthenSuccess -= OnEventCrystalStrengthenSuccess;
		}
		if ((bool)m_smeltCtrl)
		{
			m_smeltCtrl.EventOnShowItemGetPath -= OnEventShowItemGetPath;
			m_smeltCtrl.EventOnRefreshCrystal -= OnEventUIRefreshCrystal;
		}
		if ((bool)m_bagCtrl)
		{
			m_bagCtrl.EventOnShowCrystalGetWay -= OnEventBagAddShowGetWay;
			m_bagCtrl.EventOnSelectBagCrystal -= OnEventSelectBagCrystal;
		}
		if ((bool)m_filterCtrl)
		{
			HuanShouCrystalFilterPanel filterCtrl = m_filterCtrl;
			filterCtrl.ActionOnCirform = (Action)Delegate.Remove(filterCtrl.ActionOnCirform, new Action(OnEventUpdateShowCrystals));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			PlayTabPanelAnim(m_initUITab, true, true);
			m_mainCtrl.RefreshView(m_initUITab, _1: true);
			RefreshTabPanel(_1: true);
			if (m_initUITab == HuanShouCrystalGrowUITab.Decompose)
			{
				OpenBagPanel(_1: false);
			}
			else
			{
				OnBagCloseBtnClick(null);
			}
		}
		else
		{
			m_mainCtrl.RefreshView(currUITab, _1: false);
			RefreshTabPanel(_1: false);
			RefreshBagPanel(m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		if (m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf)
		{
			OnBagCloseBtnClick(null);
			return;
		}
		PlayTabPanelAnim(currUITab, false, true);
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask((Action<bool>)delegate
			{
				Pause();
			});
			if (m_closeAction != null)
			{
				Action closeAction = m_closeAction;
				m_closeAction = null;
				closeAction();
			}
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShouLevelUp);
	}

	private void OnEventSelectTab(HuanShouCrystalGrowUITab _1)
	{
		PlayTabPanelAnim(_1, true, true);
		UpdateView();
		if (_1 == HuanShouCrystalGrowUITab.Decompose && m_bagCtrl != null && !m_bagCtrl.gameObject.activeSelf)
		{
			OpenBagPanel();
		}
	}

	private void OnFilterBtnClick(UIControllerBase _1)
	{
		m_filterCtrl.SetActiveSafely(_1: true);
		m_filterCtrl.Show(_1: true);
	}

	private void OnFilterCloseBtnClick(UIControllerBase _1)
	{
		m_filterCtrl.Show(_1: false);
	}

	private void OnSortBtnClick(UIControllerBase _1)
	{
		m_sorter.isAscending = !m_sorter.isAscending;
		m_sorter.Sort(m_showCrystals);
		bool flag = m_filterCtrl != null && m_filterCtrl.IsAnySelect();
		m_bagCtrl.RefreshView(m_showCrystals, currCrystalInstanceId, _1: true, m_sorter, flag);
	}

	private void OnEventUpdateShowCrystals()
	{
		m_chooseDecomposeCrystals.Clear();
		UpdateShowCrystals();
		UpdateView();
	}

	private void OnEventUIRefreshCrystal()
	{
		if (!(m_mainCtrl.m_crystalCtrl == null))
		{
			int num = ((currCrystalInstanceId > 0 && currCrystalInstanceId == m_showPlateInfo.selectCrystalInstanceId) ? m_showPlateInfo.plateIndex : (-1));
			m_mainCtrl.m_crystalCtrl.Refresh(m_currCrystal, num);
		}
	}

	private void OnOpenCrystalBagBtnClick(UIControllerBase _1)
	{
		if (!(m_bagCtrl == null))
		{
			if (m_bagCtrl.gameObject.activeSelf)
			{
				OnBagCloseBtnClick(null);
			}
			else
			{
				OpenBagPanel();
			}
		}
	}

	private void OpenBagPanel(bool _1 = true)
	{
		m_chooseDecomposeCrystals.Clear();
		UpdateShowCrystals();
		if (_1)
		{
			m_mainCtrl.m_leftGroupStateCtrl.SetToUIStateExtra("In");
		}
		RefreshBagPanel(_1: true);
		RefreshTabPanel(_1: false);
	}

	private void OnEventSelectBagCrystal(SBSectHuanShouCrystalInstance _1)
	{
		m_currCrystal = _1;
		if (currUITab == HuanShouCrystalGrowUITab.Decompose)
		{
			if (m_chooseDecomposeCrystals.Contains(_1))
			{
				m_chooseDecomposeCrystals.Remove(_1);
			}
			else if (CanCrystalDecompose(_1, _1: true))
			{
				m_chooseDecomposeCrystals.Add(_1);
			}
		}
		RefreshTabPanel(_1: false);
		m_bagCtrl.RefreshListView(_1: false);
	}

	private void OnEventBagAddShowGetWay()
	{
		OnEventShowItemGetPath(ItemType.ItemType_HuanShouCrystal, HuanShouUtils.HuanShouTipIConId, 1);
	}

	private void OnBagCloseBtnClick(UIControllerBase _1)
	{
		m_chooseDecomposeCrystals.Clear();
		RefreshBagPanel(_1: false);
		RefreshTabPanel(_1: false);
	}

	private void OnLibraryBtnClick(UIControllerBase _1)
	{
		HuanShouCrystalCiTiaoLibraryUITask.StartTask(HuanShouCiTiaoLibraryUIType.OnlyView, currCrystalInstanceId);
	}

	private void OnBagItemChange(BagItem _1)
	{
		OnBagItemChange();
	}

	private void OnBagItemChange()
	{
		if (State == TaskState.Running && (bool)m_mainCtrl)
		{
			UpdateView();
		}
	}

	private void OnEventClickDecomposeItem(ItemInfo _1)
	{
		if (_1 != null)
		{
			OnEventShowItemGetPath(_1.ItemType, _1.ItemId, 1);
		}
	}

	private void OnEventCrystalDecomposeSuccess(long _1)
	{
		m_chooseDecomposeCrystals.Clear();
		m_currCrystal = null;
		UpdateShowCrystals();
		m_currCrystal = m_showCrystals.Find((SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance) => sBSectHuanShouCrystalInstance._0024gme() == _1);
		if (m_currCrystal == null && m_showCrystals.Count > 0)
		{
			m_currCrystal = m_showCrystals.get_Item(0);
		}
		UpdateView();
	}

	private void OnEventCrystalEvolveSuccess(SBSectHuanShouCrystalInstance _1)
	{
		if (m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf)
		{
			m_bagCtrl.RefreshListView(_1: false);
		}
	}

	private void OnEventCrystalStrengthenSuccess(SBSectHuanShouCrystalInstance _1)
	{
		if (m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf)
		{
			m_bagCtrl.RefreshListView(_1: false);
		}
	}

	private void OnEventShowItemGetPath(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, CurrentIntent, _1, Pause);
	}

	private void UpdateData()
	{
		m_sorter.value = HuanShouCrystalSortType.Default;
		m_sorter.isAscending = false;
		m_chooseDecomposeCrystals.Clear();
	}

	private void UpdateShowCrystals()
	{
		m_showCrystals.Clear();
		List<SBSectHuanShouCrystalInstance> list = GameStaticVar.gamePlayer._0024MAD();
		if (m_filterCtrl != null)
		{
			foreach (SBSectHuanShouCrystalInstance item in list)
			{
				if (m_filterCtrl.Match(item))
				{
					m_showCrystals.Add(item);
				}
			}
		}
		else
		{
			m_showCrystals.AddRange(list);
		}
		m_sorter.Sort(m_showCrystals);
		if (m_currCrystal == null || !m_showCrystals.Contains(m_currCrystal))
		{
			if (m_showCrystals.Count > 0)
			{
				m_currCrystal = m_showCrystals.get_Item(0);
			}
			else
			{
				m_currCrystal = null;
			}
		}
	}

	public bool CanCrystalEvolve(long _1)
	{
		int _2;
		return m_playerContext.GamePlayer._0024Rde(_1, out _2);
	}

	private void RefreshTabPanel(bool _1)
	{
		m_strengthenCtrl.SetActiveSafely(currUITab == HuanShouCrystalGrowUITab.Strengthen || currUITab == HuanShouCrystalGrowUITab.Decompose);
		m_smeltCtrl.SetActiveSafely(currUITab == HuanShouCrystalGrowUITab.Smelt);
		if (currUITab == HuanShouCrystalGrowUITab.Strengthen || currUITab == HuanShouCrystalGrowUITab.Decompose)
		{
			m_strengthenCtrl.RefreshView(currUITab, m_currCrystal);
		}
		else if (currUITab == HuanShouCrystalGrowUITab.Smelt)
		{
			m_smeltCtrl.RefreshView(m_currCrystal);
		}
	}

	private void PlayTabPanelAnim(HuanShouCrystalGrowUITab _1, bool _1, bool _1 = true)
	{
		if (_1 == HuanShouCrystalGrowUITab.Strengthen || currUITab == HuanShouCrystalGrowUITab.Decompose)
		{
			PlayUIProcess(m_strengthenCtrl.GetUIProcess(_1, _1));
		}
		else if (_1 == HuanShouCrystalGrowUITab.Smelt)
		{
			PlayUIProcess(m_smeltCtrl.GetUIProcess(_1, _1));
		}
	}

	private void RefreshBagPanel(bool _1)
	{
		if (!(m_bagCtrl == null))
		{
			m_bagCtrl.SetActiveSafely(_1);
			m_mainCtrl.SetTabActive(!_1);
			if (_1)
			{
				bool flag = m_filterCtrl != null && m_filterCtrl.IsAnySelect();
				m_bagCtrl.RefreshView(m_showCrystals, currCrystalInstanceId, _1: true, m_sorter, flag);
			}
		}
	}

	private bool CanCrystalDecompose(SBSectHuanShouCrystalInstance _1, bool _1)
	{
		if (_1 == null || _1._0024lme() == null)
		{
			return false;
		}
		if (_1._0024lme().IsLocked)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouCrystalLockDecompose);
			}
			return false;
		}
		return true;
	}
}
