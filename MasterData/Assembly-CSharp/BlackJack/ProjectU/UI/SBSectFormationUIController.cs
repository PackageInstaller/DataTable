using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationUIController : FormationUIControllerBase
{
	public class OrganInfo
	{
		public ConfigDataSelfBuildSectOrganInfo Info { get; private set; }

		public int UsedCount { get; private set; }

		public int TotalCount { get; private set; }

		public OrganInfo(ConfigDataSelfBuildSectOrganInfo p1, int p2, int p3)
		{
			Info = p1;
			UsedCount = p2;
			TotalCount = p3;
		}

		public void Replace(ConfigDataSelfBuildSectOrganInfo p1, int p2, int p3)
		{
			Info = p1;
			UsedCount = p2;
			TotalCount = p3;
		}
	}

	private ConfigDataSelfBuildSectCityLevelInfo m_cityLevelInfo;

	private bool m_isShowOrgan;

	private int m_currentOrganCost;

	private int m_maxOrganCost;

	private readonly Dictionary<int, int> m_type2ValidCount = new Dictionary<int, int>();

	private readonly Dictionary<int, List<OrganInfo>> m_type2OrganInfoList = new Dictionary<int, List<OrganInfo>>();

	private readonly List<SBSectFormationOrganItemUIController> m_actorCtrlList = new List<SBSectFormationOrganItemUIController>(16);

	private Dictionary<int, int> m_formationOrganId2CountDic;

	private int m_selectedOrganTypeId = 1;

	private readonly GameObjectPool<SBSectFormationTypeItemUIController> m_typeItemPool = new GameObjectPool<SBSectFormationTypeItemUIController>();

	private SBSectFormationOrganItemUIController m_lastDragOrganItemCtrl;

	private SBSectFormationOrganItemUIController m_followOrganItemCtrl;

	private Camera m_uiCamera;

	[AutoBind("./TopInfo/BattleWinConditionRoot/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_conditionText;

	[AutoBind("./TopInfo/OrganPoitRoot/FormationNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_organCostText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_backButton;

	[AutoBind("./BottomRoot/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_saveButton;

	[AutoBind("./BottomRoot/ChangeGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_modeChangeButton;

	[AutoBind("./BottomRoot/ChangeGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected ScrollRect m_typeScrollRect;

	[AutoBind("./BottomRoot/ChangeGroup/ItemScrollView/ViewPort/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_typeItemTemplate;

	[AutoBind("./BottomRoot/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_organListStateCtrl;

	[AutoBind("./BottomRoot/HeroGroup/OrganContent", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopScrollRect m_organLoopScrollRect;

	[AutoBind("./BottomRoot/HeroGroup/OrganContent", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_organObjectPool;

	[AutoBind("./DragDropRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_dragDropArea;

	[AutoBind("./SchemeRoot/SchemeGroup/Bg/SchemeDesc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_strategyDescText;

	[AutoBind("./SchemeRoot/SchemeGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_changeStrategyButton;

	[AutoBind("./RightRoot/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_resetButton;

	[AutoBind("./RightRoot/StrategyButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_tacticButton;

	[AutoBind("./BottomRoot/OneKeyButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_autoFormationButton;

	public event Action<ConfigDataSelfBuildSectOrganLevelInfo> EventOnOrganItemDragBegin;

	public event Action<ConfigDataSelfBuildSectOrganLevelInfo> EventOnClickOrganItem;

	public event Action<Vector2> EventOnOrganItemDragEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_modeChangeButton.AddClickListener(OnClickChangeMode);
		PoolInfo poolInfoByName = m_organObjectPool.GetPoolInfoByName(m_organLoopScrollRect.prefabPoolName);
		GameObjectUtility.AddControllerToGameObject<SBSectFormationOrganItemUIController>(poolInfoByName.prefab);
		m_organObjectPool.EventOnPoolObjectCreated += OnCreateOrganObject;
		m_organObjectPool.CreatePools();
		if (m_followOrganItemCtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(poolInfoByName.prefab, m_dragingRoot.transform);
			m_followOrganItemCtrl = gameObject.GetComponent<SBSectFormationOrganItemUIController>();
			m_followOrganItemCtrl.SetActiveSafely(p2: false);
		}
		m_typeItemPool.Setup(m_typeItemTemplate, m_typeItemTemplate.transform.parent.gameObject);
	}

	protected override bool CheckIsLockedFormationCharId(int p1)
	{
		return SBSectFormationUIUtility.CheckIsLockedFormationCharId(m_cityLevelInfo.CityId, p1);
	}

	public void UpdateOrganList(bool p1)
	{
		m_organListStateCtrl.SetToUIStateExtra(m_isShowOrgan ? "Organ" : "Hero", p2: false, p3: false);
		if (!m_isShowOrgan)
		{
			return;
		}
		if (p1)
		{
			m_typeScrollRect.ScrollToTop();
		}
		m_type2ValidCount.Clear();
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo())
		{
			if (!SBSectMechanismUIUtil.IsOrganUnlock(item.Key))
			{
				continue;
			}
			int num = GameStaticVar.gamePlayer._0024Qee(item.Key);
			if (num > 0)
			{
				int value = 0;
				if (!m_formationOrganId2CountDic.TryGetValue(item.Key, out value))
				{
					value = 0;
				}
				int type = (int)item.Value.Type;
				int value3;
				if (!m_type2OrganInfoList.TryGetValue(type, out var value2))
				{
					m_type2OrganInfoList.set_Item(type, value2 = new List<OrganInfo>(16));
					m_type2ValidCount.set_Item(type, value3 = 0);
				}
				if (!m_type2ValidCount.TryGetValue(type, out value3))
				{
					m_type2ValidCount.set_Item(type, value3 = 0);
				}
				if (value3 < value2.Count)
				{
					value2.get_Item(value3).Replace(item.Value, value, num);
				}
				else
				{
					value2.Add(new OrganInfo(item.Value, value, num));
				}
				m_type2ValidCount.set_Item(type, value3 + 1);
			}
		}
		int value4 = 0;
		if (!m_type2ValidCount.TryGetValue(m_selectedOrganTypeId, out value4) || value4 <= 0)
		{
			m_selectedOrganTypeId = -1;
		}
		m_typeItemPool.Deactive();
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganRepelInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganRepelInfo())
		{
			int value5 = 0;
			if (m_type2ValidCount.TryGetValue(item2.Key, out value5) && value5 > 0)
			{
				if (m_selectedOrganTypeId < 0)
				{
					m_selectedOrganTypeId = item2.Key;
				}
				SBSectFormationTypeItemUIController sBSectFormationTypeItemUIController = m_typeItemPool.Allocate(out var p2);
				if (p2)
				{
					sBSectFormationTypeItemUIController.SetButtonClickListener("m_button", OnClickOrganTypeItem);
				}
				sBSectFormationTypeItemUIController.UpdateView(item2.Value);
				sBSectFormationTypeItemUIController.SetSelected(item2.Key == m_selectedOrganTypeId);
			}
		}
		if (!m_type2ValidCount.TryGetValue(m_selectedOrganTypeId, out value4))
		{
			value4 = 0;
		}
		m_organLoopScrollRect.totalCount = value4;
		m_organLoopScrollRect.RefillCells((!p1) ? m_organLoopScrollRect.StartItemIndex : 0, p1);
	}

	public void UpdateOrganContent(Dictionary<int, int> p1, int p2)
	{
		m_formationOrganId2CountDic = p1;
		m_maxOrganCost = p2;
		m_currentOrganCost = 0;
		foreach (KeyValuePair<int, int> item in p1)
		{
			ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(item.Key);
			if (configDataSelfBuildSectOrganInfo != null)
			{
				m_currentOrganCost += configDataSelfBuildSectOrganInfo.Cost * item.Value;
			}
		}
		m_organCostText.text = m_currentOrganCost + "/" + m_maxOrganCost;
		UpdateOrganList(p1: false);
	}

	public void UpdateStrategyInfo(int p1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		m_strategyDescText.text = configDataBattleAssistInfo?.AssistDesc;
	}

	public override void UpdateFormationWinCondition(string p1)
	{
		m_conditionText.text = p1;
	}

	public void SetCityLevelInfo(ConfigDataSelfBuildSectCityLevelInfo p1)
	{
		m_cityLevelInfo = p1;
	}

	public void SetDragOrganItemInfo(int p1)
	{
		m_uiCamera = null;
		m_followOrganItemCtrl.UpdateView(p1, 0, 1);
		m_followOrganItemCtrl.SetActiveSafely(p2: true);
	}

	public void ReleaseDragOrganItem()
	{
		m_followOrganItemCtrl.SetActiveSafely(p2: false);
	}

	public void SetDragOrganItemPos(Vector2 p1)
	{
		Transform transform = m_followOrganItemCtrl.transform;
		if (m_uiCamera == null)
		{
			m_uiCamera = GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(transform.parent as RectTransform, p1, m_uiCamera, out var worldPoint))
		{
			transform.position = worldPoint;
		}
	}

	public bool CheckDragIsDrop(Vector2 p1)
	{
		return RectTransformUtility.RectangleContainsScreenPoint(m_dragDropArea, p1, GetComponentInParent<Camera>());
	}

	private void OnCreateOrganObject(string p1, GameObject p2)
	{
		SBSectFormationOrganItemUIController component = p2.gameObject.GetComponent<SBSectFormationOrganItemUIController>();
		component.Init(component);
		component.RegisterItemClickEvent(OnClickOrganItem);
		component.RegisterItemNeedFillEvent(OnFillOrganItem);
		component.EventOnDragBegin += OnOrganItemDragBegin;
		component.EventOnDrag += OnOrganItemDrag;
		component.EventOnDragEnd += OnOrganItemDragEnd;
		component.SetParentScrollRect(m_organLoopScrollRect);
		m_actorCtrlList.Add(component);
	}

	private void OnClickOrganItem(UIControllerBase p1)
	{
		SBSectFormationOrganItemUIController sBSectFormationOrganItemUIController = p1 as SBSectFormationOrganItemUIController;
		if (!(sBSectFormationOrganItemUIController == null) && EventOnClickOrganItem != null)
		{
			EventOnClickOrganItem(sBSectFormationOrganItemUIController.LevelInfo);
		}
	}

	private void OnFillOrganItem(UIControllerBase p1)
	{
		SBSectFormationOrganItemUIController sBSectFormationOrganItemUIController = p1 as SBSectFormationOrganItemUIController;
		if (!(sBSectFormationOrganItemUIController == null))
		{
			int itemIndex = sBSectFormationOrganItemUIController.ItemIndex;
			if (m_type2OrganInfoList.TryGetValue(m_selectedOrganTypeId, out var value) && itemIndex < value.Count)
			{
				OrganInfo organInfo = value.get_Item(itemIndex);
				sBSectFormationOrganItemUIController.UpdateView(organInfo.Info, organInfo.UsedCount, organInfo.TotalCount);
			}
		}
	}

	private void OnOrganItemDragBegin(SBSectFormationOrganItemUIController p1)
	{
		if (!m_isShowOrgan)
		{
			return;
		}
		if (p1.OrganInfo.Cost + m_currentOrganCost > m_maxOrganCost)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectFormationPointExceedTip);
			return;
		}
		m_lastDragOrganItemCtrl = p1;
		m_lastDragOrganItemCtrl.SetStateOnDrag(p1: true);
		SetDragOrganItemInfo(m_lastDragOrganItemCtrl.OrganInfo.ID);
		if (EventOnOrganItemDragBegin != null)
		{
			EventOnOrganItemDragBegin(p1.LevelInfo);
		}
	}

	private void OnOrganItemDrag(SBSectFormationOrganItemUIController p1, Vector2 p2)
	{
		if (!(m_lastDragOrganItemCtrl == null) && m_isShowOrgan)
		{
			SetDragOrganItemPos(p2);
		}
	}

	private void OnOrganItemDragEnd(SBSectFormationOrganItemUIController p1, Vector2 p2)
	{
		if (!(m_lastDragOrganItemCtrl == null) && m_isShowOrgan)
		{
			m_lastDragOrganItemCtrl.SetStateOnDrag(p1: false);
			m_lastDragOrganItemCtrl = null;
			ReleaseDragOrganItem();
			if (EventOnOrganItemDragEnd != null)
			{
				EventOnOrganItemDragEnd(p2);
			}
		}
	}

	private void OnClickOrganTypeItem(UIControllerBase p1)
	{
		SBSectFormationTypeItemUIController sBSectFormationTypeItemUIController = p1 as SBSectFormationTypeItemUIController;
		if (sBSectFormationTypeItemUIController == null || m_selectedOrganTypeId == sBSectFormationTypeItemUIController.TypeInfo.ID)
		{
			return;
		}
		foreach (SBSectFormationTypeItemUIController item in m_typeItemPool.GetList())
		{
			if (item.TypeInfo.ID == m_selectedOrganTypeId)
			{
				item.SetSelected(p1: false);
				break;
			}
		}
		sBSectFormationTypeItemUIController.SetSelected(p1: true);
		m_selectedOrganTypeId = sBSectFormationTypeItemUIController.TypeInfo.ID;
		UpdateOrganList(p1: true);
	}

	private void OnClickChangeMode()
	{
		m_isShowOrgan = !m_isShowOrgan;
		UpdateOrganList(p1: true);
		if (!m_isShowOrgan)
		{
			UpdateFormationCharList(p1: true);
		}
	}
}
