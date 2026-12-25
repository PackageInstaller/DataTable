using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateUIController : UIControllerBase
{
	public Action actionOnHandleReturn;

	public Action<DelegateDistrictInfo> actionOnHandleMapItemClick;

	public Action<ILBProcessingDelegateMissionBase> actionOnHandleBackBtnClick;

	public Action<ILBProcessingDelegateMissionBase> actionOnHandleReceiveBtnClick;

	public Action actionOnReputationBtnClicked;

	public Action actionOnExplainBtnClicked;

	public Action actionOnStashBtnClicked;

	private List<DelegateSlotItemUIController> m_slotList = new List<DelegateSlotItemUIController>();

	private DelegateSlotItemUIController m_coSlot;

	private DelegateSlotStashButtonUIController m_stashBtn;

	private DelegateProgressDetailUIController m_progressDetailCtrl;

	private List<DelegateMapItemUIController> m_itemCtrlList = new List<DelegateMapItemUIController>();

	private List<DelegateDistrictInfo> m_districtDataList = new List<DelegateDistrictInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./ScrollRect/MapGroup/MapList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_mapItemPool;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./DispatchScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dispatchSlotGroupRoot;

	[AutoBind("./DispatchScrollView/Viewport/Content/CoDispatchItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_coDispatchSlotRoot;

	[AutoBind("./DispatchScrollView/Viewport/Content/Treasure", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_stashDispatchSlotRoot;

	[AutoBind("./DispatchScrollView/ReputationButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_reputationBtn;

	[AutoBind("./SetupButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quickUseBtn;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./DispatchScrollView/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_progressDetailObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		int num = 0;
		for (int i = 0; i < m_dispatchSlotGroupRoot.transform.childCount; i++)
		{
			GameObject gameObject = m_dispatchSlotGroupRoot.transform.GetChild(i).gameObject;
			if (gameObject == m_coDispatchSlotRoot)
			{
				m_coSlot = InitSlot(gameObject);
				continue;
			}
			if (gameObject == m_stashDispatchSlotRoot)
			{
				m_stashBtn = GameObjectUtility.AddControllerToGameObject<DelegateSlotStashButtonUIController>(gameObject);
				m_stashBtn.actionOnBtnClicked = OnStashBtnClicked;
				continue;
			}
			DelegateSlotItemUIController delegateSlotItemUIController = InitSlot(gameObject);
			delegateSlotItemUIController.Init(num);
			m_slotList.Add(delegateSlotItemUIController);
			num++;
		}
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_mapItemPool.Init(OnMapItemInit, null, null);
		m_explainBtn.onClick.AddListener(OnExplainBtnClicked);
		m_reputationBtn.onClick.AddListener(OnReputationBtnClicked);
		m_progressDetailCtrl = GameObjectUtility.AddControllerToGameObject<DelegateProgressDetailUIController>(m_progressDetailObj);
	}

	private DelegateSlotItemUIController InitSlot(GameObject p1)
	{
		DelegateSlotItemUIController delegateSlotItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateSlotItemUIController>(p1);
		delegateSlotItemUIController.actionOnHandleBackBtnClick = OnHandleBackBtnClick;
		delegateSlotItemUIController.actionOnHandleReceiveBtnClick = OnHandleReceiveBtnClick;
		return delegateSlotItemUIController;
	}

	private void OnMapItemInit(GameObjectPool.PoolObjHolder p1)
	{
		DelegateMapItemUIController delegateMapItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateMapItemUIController>(p1.obj);
		delegateMapItemUIController.actionOnMapItemClick = (Action<DelegateMapItemUIController>)Delegate.Combine(delegateMapItemUIController.actionOnMapItemClick, new Action<DelegateMapItemUIController>(OnMapItemCtrlClick));
		p1.AddComponent(delegateMapItemUIController);
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnHandleReturn != null)
		{
			actionOnHandleReturn();
		}
	}

	private void OnHandleBackBtnClick(ILBProcessingDelegateMissionBase p1)
	{
		if (actionOnHandleBackBtnClick != null)
		{
			actionOnHandleBackBtnClick(p1);
		}
	}

	private void OnHandleReceiveBtnClick(ILBProcessingDelegateMissionBase p1)
	{
		if (actionOnHandleReceiveBtnClick != null)
		{
			actionOnHandleReceiveBtnClick(p1);
		}
	}

	private void OnReputationBtnClicked()
	{
		if (actionOnReputationBtnClicked != null)
		{
			actionOnReputationBtnClicked();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}

	private void OnStashBtnClicked()
	{
		if (actionOnStashBtnClicked != null)
		{
			actionOnStashBtnClicked();
		}
	}

	public void UpdateDistricts(Dictionary<int, DelegateDistrictInfo> p1, IEnumerable<ConfigDataDelegateMissionInfo> p2)
	{
		DelegateDistrictInfo delegateDistrictInfo = null;
		m_districtDataList.Clear();
		m_itemCtrlList.Clear();
		m_mapItemPool.ReleaseAll();
		foreach (KeyValuePair<int, DelegateDistrictInfo> item in p1)
		{
			if (item.Value.isLocked)
			{
				if (item.Value.configInfo != null && !item.Value.HasLimitTime && (delegateDistrictInfo == null || delegateDistrictInfo.configInfo.OpenID > item.Value.configInfo.OpenID))
				{
					delegateDistrictInfo = item.Value;
				}
			}
			else
			{
				m_districtDataList.Add(item.Value);
			}
		}
		if (delegateDistrictInfo != null)
		{
			foreach (KeyValuePair<int, DelegateDistrictInfo> item2 in p1)
			{
				if (item2.Value.isLocked && item2.Value.configInfo != null && !item2.Value.HasLimitTime && delegateDistrictInfo.configInfo.OpenID == item2.Value.configInfo.OpenID)
				{
					m_districtDataList.Add(item2.Value);
				}
			}
		}
		m_districtDataList.Sort(DistrictDataSortor);
		for (int i = 0; i < m_districtDataList.Count; i++)
		{
			DelegateMapItemUIController delegateMapItemUIController = m_mapItemPool.FetchComponent<DelegateMapItemUIController>();
			delegateMapItemUIController.UpdateView(m_districtDataList.get_Item(i));
			m_itemCtrlList.Add(delegateMapItemUIController);
		}
	}

	public void UpdateSlots(int p1, List<ILBProcessingDelegateMissionBase> p2, bool p3)
	{
		bool flag = false;
		int num = 0;
		for (int i = 0; i < p2.Count; i++)
		{
			ILBProcessingDelegateMissionBase iLBProcessingDelegateMissionBase = p2.get_Item(i);
			if (ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(iLBProcessingDelegateMissionBase._0024wrD()).Type == DelegateType.DelegateType_Assist)
			{
				if (iLBProcessingDelegateMissionBase._0024ZrD())
				{
					m_coSlot.transform.SetSiblingIndex(1);
				}
				else
				{
					m_coSlot.transform.SetAsLastSibling();
				}
				m_coSlot.UpdateView(p1: false, iLBProcessingDelegateMissionBase, p3);
				flag = true;
			}
			else if (num < m_slotList.Count && !iLBProcessingDelegateMissionBase._0024ZrD())
			{
				m_slotList.get_Item(num).UpdateView(num >= p1, iLBProcessingDelegateMissionBase, p3);
				num++;
			}
		}
		for (int j = num; j < m_slotList.Count; j++)
		{
			m_slotList.get_Item(j).UpdateView(j >= p1, (ILBProcessingDelegateMissionBase)null, p3);
		}
		int completeMissionCount = DelegateUIUtility.GetCompleteMissionCount(p1: true);
		if (completeMissionCount > 0)
		{
			m_stashBtn.SetActiveSafely(p2: true);
			m_stashBtn.SetState(DelegateSlotStashButtonUIController.EState.Normal);
			m_stashBtn.SetCount(completeMissionCount);
		}
		else
		{
			m_stashBtn.SetActiveSafely(p2: false);
		}
		if (!flag)
		{
			List<WaitCooperateDelegateMissionInfo> p4 = GameStaticVar.gamePlayer._0024HrD();
			m_coSlot.UpdateView(p1: false, p4.GetValueSafely(0), p3);
			m_coSlot.transform.SetAsLastSibling();
		}
	}

	public void UpdateProgress()
	{
		if (DelegateUIUtility.GetStashMissionSlotCount() > 0)
		{
			m_progressDetailCtrl.SetActiveSafely(p2: true);
			m_progressDetailCtrl.UpdateView();
		}
		else
		{
			m_progressDetailCtrl.SetActiveSafely(p2: false);
		}
		m_quickUseBtn.SetActiveSafely(DelegateSoulScrollQuickUseUtility.HasQuickUseItemInBag());
	}

	public void ResetScrollRect()
	{
		m_scrollRect.horizontalNormalizedPosition = 0f;
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void RefreshRedPointState()
	{
		foreach (DelegateMapItemUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.RefreshRedPointState();
		}
	}

	private int DistrictDataSortor(DelegateDistrictInfo p1, DelegateDistrictInfo p2)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			bool flag = Singleton<GuideManager>.Instance.NeedSortActorId((int)p1.type);
			bool flag2 = Singleton<GuideManager>.Instance.NeedSortActorId((int)p2.type);
			if (flag != flag2)
			{
				return flag2.CompareTo(flag);
			}
		}
		if (p1.HasLimitTime != p2.HasLimitTime)
		{
			if (!p1.HasLimitTime)
			{
				return 1;
			}
			return -1;
		}
		if (p1.HasLimitTime)
		{
			return p1.configInfo.OpenID - p2.configInfo.OpenID;
		}
		if (p1.isLocked != p2.isLocked)
		{
			if (!p1.isLocked)
			{
				return -1;
			}
			return 1;
		}
		if (p1.configInfo.OpenID != p2.configInfo.OpenID)
		{
			return p1.configInfo.OpenID - p2.configInfo.OpenID;
		}
		return p1.configInfo.ID - p2.configInfo.ID;
	}

	private void OnMapItemCtrlClick(DelegateMapItemUIController p1)
	{
		if (actionOnHandleMapItemClick != null)
		{
			actionOnHandleMapItemClick(p1.districtInfo);
		}
	}
}
