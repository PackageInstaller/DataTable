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
			SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024CEe().GetValueSafely(plateIndex);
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
			return m_currCrystal._0024vne();
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouCrystalGrowUITask StartTask(UIIntent p1, HuanShouCrystalGrowUITab p2, long p3 = 0L, int p4 = -1, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouCrystalGrowUITask).Name);
		uIIntentReturnable.SetParam("UITab", p2);
		uIIntentReturnable.SetParam("CrystalId", p3);
		uIIntentReturnable.SetParam("PlateIndex", p4);
		HuanShouCrystalGrowUITask huanShouCrystalGrowUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p5) as HuanShouCrystalGrowUITask;
		if (huanShouCrystalGrowUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(HuanShouCrystalGrowUITask).Name);
		}
		return huanShouCrystalGrowUITask;
	}

	public HuanShouCrystalGrowUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			if (m_currCrystal != null)
			{
				m_currCrystal = m_playerContext.GamePlayer._0024yee(m_currCrystal._0024vne());
			}
			StartUpdatePipeLine();
		}
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
				m_currCrystal = m_playerContext.GamePlayer._0024yee(structParam);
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
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024mPd(OnBagItemChange, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024mPd(OnBagItemChange, ItemType.ItemType_Currency, 0);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnBagItemChange);
		m_playerContext.GamePlayer._0024MPd(OnBagItemChange, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024MPd(OnBagItemChange, ItemType.ItemType_Currency, 0);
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
			m_bagCtrl.SetActiveSafely(p2: false);
		}
		if ((bool)m_filterCtrl)
		{
			m_filterCtrl.SetActiveSafely(p2: false);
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			PlayTabPanelAnim(m_initUITab, p2: true);
			m_mainCtrl.RefreshView(m_initUITab, p2: true);
			RefreshTabPanel(p1: true);
			if (m_initUITab == HuanShouCrystalGrowUITab.Decompose)
			{
				OpenBagPanel(p1: false);
			}
			else
			{
				OnBagCloseBtnClick(null);
			}
		}
		else
		{
			m_mainCtrl.RefreshView(currUITab, p2: false);
			RefreshTabPanel(p1: false);
			RefreshBagPanel(m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		if (m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf)
		{
			OnBagCloseBtnClick(null);
			return;
		}
		PlayTabPanelAnim(currUITab, p2: false);
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask((bool flag2) =>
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

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShouLevelUp);
	}

	private void OnEventSelectTab(HuanShouCrystalGrowUITab p1)
	{
		PlayTabPanelAnim(p1, p2: true);
		UpdateView();
		if (p1 == HuanShouCrystalGrowUITab.Decompose && m_bagCtrl != null && !m_bagCtrl.gameObject.activeSelf)
		{
			OpenBagPanel();
		}
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
		m_filterCtrl.SetActiveSafely(p2: true);
		m_filterCtrl.Show(p1: true);
	}

	private void OnFilterCloseBtnClick(UIControllerBase p1)
	{
		m_filterCtrl.Show(p1: false);
	}

	private void OnSortBtnClick(UIControllerBase p1)
	{
		m_sorter.isAscending = !m_sorter.isAscending;
		m_sorter.Sort(m_showCrystals);
		bool p2 = m_filterCtrl != null && m_filterCtrl.IsAnySelect();
		m_bagCtrl.RefreshView(m_showCrystals, currCrystalInstanceId, p3: true, m_sorter, p2);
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
			int p = ((currCrystalInstanceId > 0 && currCrystalInstanceId == m_showPlateInfo.selectCrystalInstanceId) ? m_showPlateInfo.plateIndex : (-1));
			m_mainCtrl.m_crystalCtrl.Refresh(m_currCrystal, p);
		}
	}

	private void OnOpenCrystalBagBtnClick(UIControllerBase p1)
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

	private void OpenBagPanel(bool p1 = true)
	{
		m_chooseDecomposeCrystals.Clear();
		UpdateShowCrystals();
		if (p1)
		{
			m_mainCtrl.m_leftGroupStateCtrl.SetToUIStateExtra("In");
		}
		RefreshBagPanel(p1: true);
		RefreshTabPanel(p1: false);
	}

	private void OnEventSelectBagCrystal(SBSectHuanShouCrystalInstance p1)
	{
		m_currCrystal = p1;
		if (currUITab == HuanShouCrystalGrowUITab.Decompose)
		{
			if (m_chooseDecomposeCrystals.Contains(p1))
			{
				m_chooseDecomposeCrystals.Remove(p1);
			}
			else if (CanCrystalDecompose(p1, p2: true))
			{
				m_chooseDecomposeCrystals.Add(p1);
			}
		}
		RefreshTabPanel(p1: false);
		m_bagCtrl.RefreshListView(p1: false);
	}

	private void OnEventBagAddShowGetWay()
	{
		OnEventShowItemGetPath(ItemType.ItemType_HuanShouCrystal, HuanShouUtils.HuanShouTipIConId, 1);
	}

	private void OnBagCloseBtnClick(UIControllerBase p1)
	{
		m_chooseDecomposeCrystals.Clear();
		RefreshBagPanel(p1: false);
		RefreshTabPanel(p1: false);
	}

	private void OnLibraryBtnClick(UIControllerBase p1)
	{
		HuanShouCrystalCiTiaoLibraryUITask.StartTask(HuanShouCiTiaoLibraryUIType.OnlyView, currCrystalInstanceId);
	}

	private void OnBagItemChange(BagItem p1)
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

	private void OnEventClickDecomposeItem(ItemInfo p1)
	{
		if (p1 != null)
		{
			OnEventShowItemGetPath(p1.ItemType, p1.ItemId, 1);
		}
	}

	private void OnEventCrystalDecomposeSuccess(long p1)
	{
		m_chooseDecomposeCrystals.Clear();
		m_currCrystal = null;
		UpdateShowCrystals();
		m_currCrystal = m_showCrystals.Find((SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance) => sBSectHuanShouCrystalInstance._0024vne() == p1);
		if (m_currCrystal == null && m_showCrystals.Count > 0)
		{
			m_currCrystal = m_showCrystals.get_Item(0);
		}
		UpdateView();
	}

	private void OnEventCrystalEvolveSuccess(SBSectHuanShouCrystalInstance p1)
	{
		if (m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf)
		{
			m_bagCtrl.RefreshListView(p1: false);
		}
	}

	private void OnEventCrystalStrengthenSuccess(SBSectHuanShouCrystalInstance p1)
	{
		if (m_bagCtrl != null && m_bagCtrl.gameObject.activeSelf)
		{
			m_bagCtrl.RefreshListView(p1: false);
		}
	}

	private void OnEventShowItemGetPath(ItemType p1, int p2, int p3)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, CurrentIntent, p3, Pause);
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
		List<SBSectHuanShouCrystalInstance> list = GameStaticVar.gamePlayer._0024OBD();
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

	public bool CanCrystalEvolve(long p1)
	{
		int p2;
		return m_playerContext.GamePlayer._0024aEe(p1, out p2);
	}

	private void RefreshTabPanel(bool p1)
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

	private void PlayTabPanelAnim(HuanShouCrystalGrowUITab p1, bool p2, bool p3 = true)
	{
		if (p1 == HuanShouCrystalGrowUITab.Strengthen || currUITab == HuanShouCrystalGrowUITab.Decompose)
		{
			PlayUIProcess(m_strengthenCtrl.GetUIProcess(p2, p3));
		}
		else if (p1 == HuanShouCrystalGrowUITab.Smelt)
		{
			PlayUIProcess(m_smeltCtrl.GetUIProcess(p2, p3));
		}
	}

	private void RefreshBagPanel(bool p1)
	{
		if (!(m_bagCtrl == null))
		{
			m_bagCtrl.SetActiveSafely(p1);
			m_mainCtrl.SetTabActive(!p1);
			if (p1)
			{
				bool p2 = m_filterCtrl != null && m_filterCtrl.IsAnySelect();
				m_bagCtrl.RefreshView(m_showCrystals, currCrystalInstanceId, p3: true, m_sorter, p2);
			}
		}
	}

	private bool CanCrystalDecompose(SBSectHuanShouCrystalInstance p1, bool p2)
	{
		if (p1 == null || p1._0024aNe() == null)
		{
			return false;
		}
		if (p1._0024aNe().IsLocked)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouCrystalLockDecompose);
			}
			return false;
		}
		return true;
	}
}
