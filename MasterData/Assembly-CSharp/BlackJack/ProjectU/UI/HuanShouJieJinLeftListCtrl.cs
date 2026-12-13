using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinLeftListCtrl : UIControllerBase
{
	public HuanShouCrystalFilterPanel m_filterPanel;

	public int m_curPlanIdx;

	private List<SBSectHuanShouCrystalInstance> m_crystalInstances = new List<SBSectHuanShouCrystalInstance>();

	private List<SBSectHuanShouCrystalPlanInfo> m_crystalPlanInfos = new List<SBSectHuanShouCrystalPlanInfo>();

	private HuanShouJieJinUITask.E_JieJinUIType m_uiType;

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	private List<ToggleStateBtnUIController> m_toggleList = new List<ToggleStateBtnUIController>();

	private List<HuanShouJieJinLeftCrtItemCtrl> m_itemCtrls = new List<HuanShouJieJinLeftCrtItemCtrl>();

	private SBSectHuanShouCrystalInstance m_curBagItem;

	private GameObjectPool<HuanShouJieJinItemUIController> m_jieJinPool = new GameObjectPool<HuanShouJieJinItemUIController>();

	private HuanShouJieJinItemUIController m_curPlateCtrl;

	public int m_isAscend = 1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Panel1/Pattern2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_pattern2;

	[AutoBind("./Panel1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panel1;

	[AutoBind("./Panel1/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomGroup;

	[AutoBind("./Panel1/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sortButton;

	[AutoBind("./Panel1/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_ordertButton;

	[AutoBind("./Panel1/ScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopRect;

	[AutoBind("./Panel1/ScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_pool;

	[AutoBind("./Panel1/ScrollView1/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_prefab;

	[AutoBind("./Panel1/ScrollView2/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_planContent;

	[AutoBind("./Panel1/ScrollView2/Viewport/Content/Plan1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_plan1;

	[AutoBind("./Panel1/BottomGroup/CrystalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_crystalButton;

	[AutoBind("./Panel1/BottomGroup/PlateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_plateButton;

	[AutoBind("./Panel1/FliterDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fliterDummy;

	public SBSectHuanShouCrystalPlanInfo CurHuanShouPlanInfo
	{
		get
		{
			if (m_crystalPlanInfos.Count <= m_curPlanIdx)
			{
				return null;
			}
			return m_crystalPlanInfos.get_Item(m_curPlanIdx);
		}
	}

	public SBSectHuanShouCrystalInstance CurPrefabInstance
	{
		get
		{
			if (m_crystalInstances.Count <= 0)
			{
				return null;
			}
			return m_crystalInstances.get_Item(0);
		}
	}

	public event Action<HuanShouJieJinItemUIController> EventOnJieJinItemClick;

	public event Action<HuanShouJieJinUITask.E_JieJinUIType> EventOnToggleClick;

	public event Action<HuanShouJieJinLeftCrtItemCtrl> EventOnItemClick;

	public void UpdatePanel(HuanShouJieJinUITask.E_JieJinUIType _1, int _1 = 0)
	{
		m_uiType = _1;
		m_curPlanIdx = _1;
		UpdateData();
		ChgShowType(m_uiType);
		UpdateBtnState();
	}

	public void UpdateData()
	{
		m_crystalPlanInfos = GameStaticVar.gamePlayer._0024ude();
		List<SBSectHuanShouCrystalInstance> list = GameStaticVar.gamePlayer._0024MAD();
		m_crystalInstances.Clear();
		foreach (SBSectHuanShouCrystalInstance item in list)
		{
			if (m_filterPanel.Match(item) && (CurHuanShouPlanInfo == null || !CurHuanShouPlanInfo.SlotCrystalIdList.Contains(item._0024gme())))
			{
				m_crystalInstances.Add(item);
			}
		}
		if (m_crystalPlanInfos.get_Item(m_curPlanIdx) == null || !m_crystalPlanInfos.get_Item(m_curPlanIdx)._0024Ylb())
		{
			m_curPlanIdx = m_crystalPlanInfos.FindIndex((SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo) => sBSectHuanShouCrystalPlanInfo?._0024Ylb() ?? false);
		}
		m_crystalInstances.Sort(BagItemRareCompare);
	}

	public void CleanCache()
	{
		m_filterPanel.InitSortAndFilter(0, 0, 0, 0, 0);
		m_curPlanIdx = 0;
	}

	public void SetCurPlanIdx(int _1)
	{
		m_curPlanIdx = Mathf.Clamp(_1, 0, m_crystalPlanInfos.Count);
	}

	public static void SetSortText(Button _1, HuanShouCrystalFilterPanel _1)
	{
		bool flag = false;
		if (_1 != null)
		{
			flag = _1.IsAnySelect();
		}
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			if (flag)
			{
				component.SetToUIStateExtra("Orange");
			}
			else
			{
				component.SetToUIStateExtra("Blue");
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup.actionOnSelectionChanged = ActionOnModeChanged;
		AddLinBao(m_plateButton, HuanShouJieJinUITask.E_JieJinUIType.JinPan);
		AddLinBao(m_crystalButton, HuanShouJieJinUITask.E_JieJinUIType.Bag);
		m_jieJinPool.Setup(m_plan1.gameObject, m_planContent);
		m_plan1.SetActiveSafely(_1: false);
		InitScrollRect();
		m_filterPanel = HuanShouCrystalFilterPanel.CreatePanel(m_fliterDummy.transform);
		m_filterPanel.InitSortAndFilter(0, 0, 0, 0, 0);
		m_filterPanel.SetActiveSafely(_1: false);
		m_filterPanel.ActionOnCirform = OnFilterItemClose;
		m_sortButton.onClick.AddListener(OnSortCb);
		m_ordertButton.onClick.AddListener(OnOrderCb);
	}

	private void UpdateBtnState()
	{
		m_toggleGroup._0024tSb((m_uiType == HuanShouJieJinUITask.E_JieJinUIType.JinPan) ? m_plateButton : m_crystalButton);
		m_ordertButton.SetActiveSafely(m_uiType == HuanShouJieJinUITask.E_JieJinUIType.Bag);
		m_sortButton.SetActiveSafely(m_uiType == HuanShouJieJinUITask.E_JieJinUIType.Bag);
		if (m_uiType == HuanShouJieJinUITask.E_JieJinUIType.Bag)
		{
			m_ordertButton.GetComponent<CommonUIStateController>().SetToUIStateExtra((m_isAscend == 0) ? "Down" : "Up", true);
			SetSortText(m_sortButton, m_filterPanel);
		}
	}

	private void OnSortCb()
	{
		m_filterPanel.Show(_1: true);
	}

	private void OnOrderCb()
	{
		m_isAscend = ((m_isAscend != 1) ? 1 : 0);
		UpdateData();
		ChgShowType(m_uiType);
		UpdateBtnState();
	}

	private void OnFilterItemClose()
	{
		UpdateData();
		ChgShowType(m_uiType, _1: true);
		UpdateBtnState();
	}

	private void AddLinBao(ToggleStateBtnUIController _1, HuanShouJieJinUITask.E_JieJinUIType _1)
	{
		m_toggleList.Add(_1);
		_1._0024xSb(_1);
		_1._0024vSb();
		m_toggleGroup._0024USb(_1);
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController _1)
	{
		if ((HuanShouJieJinUITask.E_JieJinUIType)_1._0024XSb() != m_uiType)
		{
			HuanShouJieJinUITask.E_JieJinUIType e_JieJinUIType = (HuanShouJieJinUITask.E_JieJinUIType)_1._0024XSb();
			ChgShowType(e_JieJinUIType);
			UpdateBtnState();
			if (EventOnToggleClick != null)
			{
				EventOnToggleClick(e_JieJinUIType);
			}
		}
	}

	private void ChgShowType(HuanShouJieJinUITask.E_JieJinUIType _1, bool _1 = false)
	{
		m_uiType = _1;
		if (m_uiType == HuanShouJieJinUITask.E_JieJinUIType.JinPan)
		{
			m_panel1.SetToUIStateExtra("ScrollView2");
			ShowPlateList();
		}
		else
		{
			m_panel1.SetToUIStateExtra("ScrollView1");
			ShowBagList(_1);
		}
		UpdateBtnState();
	}

	private void ShowPlateList()
	{
		m_jieJinPool.Deactive();
		int num = 0;
		foreach (SBSectHuanShouCrystalPlanInfo crystalPlanInfo in m_crystalPlanInfos)
		{
			bool  = false;
			HuanShouJieJinItemUIController huanShouJieJinItemUIController = m_jieJinPool.Allocate(out );
			if ()
			{
				huanShouJieJinItemUIController.EventOnClick += JieJinCtrlOnEventOnClick;
			}
			huanShouJieJinItemUIController.ShowItem(crystalPlanInfo, num);
			if (huanShouJieJinItemUIController.Index == m_curPlanIdx && crystalPlanInfo != null && crystalPlanInfo._0024Ylb())
			{
				m_curPlateCtrl = huanShouJieJinItemUIController;
			}
			num++;
		}
		if (m_curPlateCtrl != null)
		{
			m_curPlateCtrl.SetSelect(_1: true);
		}
	}

	private void JieJinCtrlOnEventOnClick(HuanShouJieJinItemUIController _1)
	{
		if (m_curPlanIdx != _1.Index && EventOnJieJinItemClick != null)
		{
			EventOnJieJinItemClick(_1);
		}
	}

	private void InitScrollRect()
	{
		m_pool.GetPoolInfoByName("bagItem");
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_pool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		HuanShouJieJinLeftCrtItemCtrl huanShouJieJinLeftCrtItemCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouJieJinLeftCrtItemCtrl>(_1);
		huanShouJieJinLeftCrtItemCtrl.Init();
		huanShouJieJinLeftCrtItemCtrl.RegisterItemClickEvent(OnBagItemClick);
		huanShouJieJinLeftCrtItemCtrl.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrls.Add(huanShouJieJinLeftCrtItemCtrl);
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		HuanShouJieJinLeftCrtItemCtrl huanShouJieJinLeftCrtItemCtrl = _1 as HuanShouJieJinLeftCrtItemCtrl;
		if (!(huanShouJieJinLeftCrtItemCtrl == null))
		{
			int itemIndex = huanShouJieJinLeftCrtItemCtrl.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_crystalInstances.Count)
			{
				SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = m_crystalInstances.get_Item(itemIndex);
				huanShouJieJinLeftCrtItemCtrl.ShowItem(sBSectHuanShouCrystalInstance);
				huanShouJieJinLeftCrtItemCtrl.SetActiveSafely(_1: true);
			}
			else
			{
				huanShouJieJinLeftCrtItemCtrl.ShowItem(null);
			}
		}
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		HuanShouJieJinLeftCrtItemCtrl huanShouJieJinLeftCrtItemCtrl = _1 as HuanShouJieJinLeftCrtItemCtrl;
		if (huanShouJieJinLeftCrtItemCtrl == null)
		{
			return;
		}
		if (huanShouJieJinLeftCrtItemCtrl.m_huanShouCryStalInfo == null)
		{
			if (EventOnItemClick != null)
			{
				EventOnItemClick(huanShouJieJinLeftCrtItemCtrl);
			}
			return;
		}
		foreach (HuanShouJieJinLeftCrtItemCtrl itemCtrl in m_itemCtrls)
		{
			if (itemCtrl.m_huanShouCryStalInfo != null)
			{
				itemCtrl.SetSelect(_1: false);
			}
		}
		huanShouJieJinLeftCrtItemCtrl.SetSelect(_1: true);
		if (m_curBagItem != huanShouJieJinLeftCrtItemCtrl.m_huanShouCryStalInfo && EventOnItemClick != null)
		{
			EventOnItemClick(huanShouJieJinLeftCrtItemCtrl);
		}
	}

	private void ShowBagList(bool _1 = false)
	{
		int totalCount = m_crystalInstances.Count + 1;
		m_loopRect.totalCount = totalCount;
		_ = m_loopRect.normalizedPosition;
		m_loopRect.RefillCells((!_1) ? m_loopRect.StartItemIndex : 0, _1);
		if (_1)
		{
			ResetScrollViewToTop();
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopRect.normalizedPosition = Vector2.one;
	}

	public int BagItemRareCompare(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		_1._0024hme();
		_1._0024hme();
		int num = _1._0024Gme() - _1._0024Gme();
		int num2 = _1._0024fme() - _1._0024fme();
		int num3 = 0;
		if (num != 0)
		{
			return num * m_isAscend;
		}
		return num2 * m_isAscend;
	}
}
