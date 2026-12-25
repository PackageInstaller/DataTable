using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationTacticUIController : UIControllerBase
{
	private int m_maxCharacterCount;

	private readonly List<SBSectFormationUITask.FormationActorTacticInfo> m_tacticInfoList = new List<SBSectFormationUITask.FormationActorTacticInfo>();

	private Camera m_uiCamera;

	private SBSectFormationTacticHeroItemController m_draggingItemCtrl;

	private SBSectFormationTacticOrderItemController m_lastDragOrderItemCtrl;

	private readonly GameObjectPool<SBSectFormationTacticOrderItemController> m_orderItemPool = new GameObjectPool<SBSectFormationTacticOrderItemController>();

	private readonly GameObjectPool<SBSectFormationTacticHeroItemController> m_heroItemPool = new GameObjectPool<SBSectFormationTacticHeroItemController>();

	private SBSectFormationTacticHeroItemController m_selectedHeroItemCtrl;

	private readonly List<SBSectFormationTacticItemController> m_tacticItemCtrlList = new List<SBSectFormationTacticItemController>();

	[AutoBind("./OperationalStrategyPanel", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./OperationalStrategyPanel/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBGButton;

	[AutoBind("./OperationalStrategyPanel/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./OperationalStrategyPanel/Detail/HeroGroup/Group1/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_orderItemTemplate;

	[AutoBind("./OperationalStrategyPanel/Detail/HeroGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_orderItemGroup1;

	[AutoBind("./OperationalStrategyPanel/Detail/HeroGroup/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_orderItemGroup2;

	[AutoBind("./OperationalStrategyPanel/Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./AdjustPanel", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_adjustPanelStateCtrl;

	[AutoBind("./AdjustPanel/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_adjustBackBGButton;

	[AutoBind("./AdjustPanel/Detail/HeroGroup/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_adjustHeroItemGroup;

	[AutoBind("./AdjustPanel/Detail/DescGroup/FormScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_adjustTacticScrollRect;

	[AutoBind("./AdjustPanel/Detail/DescGroup/FormScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_adjustTacticItemGroup;

	[AutoBind("./AdjustPanel/Detail/DescGroup/FormScrollView/Viewport/Content/FormItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_adjustTacticItemTemplate;

	[AutoBind("./AdjustPanel/Detail/DescGroup/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_adjustTacticDescScrollRect;

	[AutoBind("./AdjustPanel/Detail/DescGroup/DescScrollView/Viewport/Content/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_adjustTacticItemDesc;

	[AutoBind("./Prefab/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemTemplate;

	[AutoBind("./DraggingRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_draggingRoot;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<SBSectFormationTacticHeroItemController>(m_heroItemTemplate);
		m_heroItemPool.Setup(m_heroItemTemplate, m_heroItemTemplate.transform.parent.gameObject);
		GameObjectUtility.AddControllerToGameObject<SBSectFormationTacticOrderItemController>(m_orderItemTemplate).CreateHeroItem(m_heroItemTemplate);
		m_orderItemPool.Setup(m_orderItemTemplate, m_orderItemTemplate.transform.parent.gameObject);
		if (m_draggingItemCtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_heroItemTemplate, m_draggingRoot.transform);
			m_draggingItemCtrl = gameObject.GetComponent<SBSectFormationTacticHeroItemController>();
			m_draggingItemCtrl.SetActiveSafely(p2: false);
		}
		GameObjectUtility.AddControllerToGameObject<SBSectFormationTacticItemController>(m_adjustTacticItemTemplate);
		foreach (ConfigDataSBSectActorAiTacticInfo item in ConfigDataLoader.Instance.GetAllConfigDataSBSectActorAiTacticInfoEx())
		{
			GameObject gameObject2 = GameObjectUtility.CreateObject(m_adjustTacticItemTemplate, m_adjustTacticItemGroup);
			SBSectFormationTacticItemController tacticCtrl = gameObject2.GetComponent<SBSectFormationTacticItemController>();
			tacticCtrl.m_button.AddClickListener(() =>
			{
				OnClickTacticItem(tacticCtrl);
			});
			tacticCtrl.UpdateView(item);
			m_tacticItemCtrlList.Add(tacticCtrl);
		}
		m_adjustBackBGButton.AddClickListener(OnClickCloseAdjustPanel);
	}

	public void UpdateView(List<SBSectFormationUITask.FormationActorTacticInfo> p1, int p2)
	{
		m_maxCharacterCount = p2;
		m_tacticInfoList.Clear();
		foreach (SBSectFormationUITask.FormationActorTacticInfo item in p1)
		{
			m_tacticInfoList.Add(item.Clone());
		}
		UpdateOrderItemList();
	}

	public IEnumerable<SBSectFormationUITask.FormationActorTacticInfo> GetAllTacticInfo()
	{
		foreach (SBSectFormationUITask.FormationActorTacticInfo tacticInfo in m_tacticInfoList)
		{
			yield return tacticInfo;
		}
	}

	private void UpdateOrderItemList()
	{
		m_orderItemPool.Deactive();
		m_orderItemGroup2.SetActiveSafely(m_maxCharacterCount > 5);
		for (int i = 0; i < m_maxCharacterCount; i++)
		{
			SBSectFormationTacticOrderItemController sBSectFormationTacticOrderItemController = m_orderItemPool.Allocate(out var p, (i < 5) ? m_orderItemGroup1 : m_orderItemGroup2);
			if (p)
			{
				sBSectFormationTacticOrderItemController.EventOnDragBegin += OnOrderItemDragBegin;
				sBSectFormationTacticOrderItemController.EventOnDrag += OnOrderItemDrag;
				sBSectFormationTacticOrderItemController.EventOnDragEnd += OnOrderItemDragEnd;
				sBSectFormationTacticOrderItemController.EventOnDrop += OnOrderItemDrop;
				sBSectFormationTacticOrderItemController.EventOnClickItem += OnOrderItemClick;
				sBSectFormationTacticOrderItemController.SetButtonClickListener();
			}
			sBSectFormationTacticOrderItemController.UpdateView((i < m_tacticInfoList.Count) ? m_tacticInfoList.get_Item(i) : null, i);
		}
	}

	private void OnOrderItemClick(SBSectFormationTacticOrderItemController p1)
	{
		OpenAdjustPanel(p1.TacticInfo);
	}

	private void OnOrderItemDragBegin(SBSectFormationTacticOrderItemController p1)
	{
		if (p1.TacticInfo != null)
		{
			m_lastDragOrderItemCtrl = p1;
			m_lastDragOrderItemCtrl.SetStateOnDrag(p1: true);
			m_uiCamera = null;
			m_draggingItemCtrl.UpdateView(p1.TacticInfo);
			m_draggingItemCtrl.SetActiveSafely(p2: true);
		}
	}

	private void OnOrderItemDrag(SBSectFormationTacticOrderItemController p1, Vector2 p2)
	{
		if (!(m_lastDragOrderItemCtrl == null))
		{
			SetDragOrganItemPos(p2);
		}
	}

	private void OnOrderItemDragEnd(SBSectFormationTacticOrderItemController p1)
	{
		if (!(m_lastDragOrderItemCtrl == null))
		{
			m_uiCamera = null;
			m_lastDragOrderItemCtrl.SetStateOnDrag(p1: false);
			m_lastDragOrderItemCtrl = null;
			m_draggingItemCtrl.SetActiveSafely(p2: false);
		}
	}

	private void OnOrderItemDrop(SBSectFormationTacticOrderItemController p1)
	{
		if (!(m_lastDragOrderItemCtrl == null) && p1.TacticInfo != null)
		{
			SwapTacticInfo(m_lastDragOrderItemCtrl.Index, p1.Index);
			UpdateOrderItemList();
		}
	}

	private void SetDragOrganItemPos(Vector2 p1)
	{
		Transform transform = m_draggingItemCtrl.transform;
		if (m_uiCamera == null)
		{
			m_uiCamera = GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(transform.parent as RectTransform, p1, m_uiCamera, out var worldPoint))
		{
			transform.position = worldPoint;
		}
	}

	private void SwapTacticInfo(int p1, int p2)
	{
		if (p1 != p2 && p1 < m_tacticInfoList.Count && p2 < m_tacticInfoList.Count)
		{
			SBSectFormationUITask.FormationActorTacticInfo value = m_tacticInfoList.get_Item(p1);
			m_tacticInfoList.set_Item(p1, m_tacticInfoList.get_Item(p2));
			m_tacticInfoList.set_Item(p2, value);
			int actionValue = m_tacticInfoList.get_Item(p1).ActionValue;
			m_tacticInfoList.get_Item(p1).ActionValue = m_tacticInfoList.get_Item(p2).ActionValue;
			m_tacticInfoList.get_Item(p2).ActionValue = actionValue;
		}
	}

	private void OpenAdjustPanel(SBSectFormationUITask.FormationActorTacticInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_adjustPanelStateCtrl.SetToUIStateExtra("Show");
		m_selectedHeroItemCtrl = null;
		m_heroItemPool.Deactive();
		foreach (SBSectFormationUITask.FormationActorTacticInfo tacticInfo in m_tacticInfoList)
		{
			SBSectFormationTacticHeroItemController ctrl = m_heroItemPool.Allocate(out var p2, m_adjustHeroItemGroup);
			if (p2)
			{
				ctrl.m_button.AddClickListener(() =>
				{
					OnClickAdjustHeroItem(ctrl);
				});
			}
			ctrl.UpdateView(tacticInfo);
			ctrl.SetSelect(tacticInfo.CharId == p1.CharId);
			if (tacticInfo.CharId == p1.CharId)
			{
				m_selectedHeroItemCtrl = ctrl;
			}
		}
		UpdateSelectedTacticItemInfo(p1: true);
	}

	private void OnClickCloseAdjustPanel()
	{
		m_adjustPanelStateCtrl.SetToUIStateExtra("Close");
		UpdateOrderItemList();
	}

	private void OnClickAdjustHeroItem(SBSectFormationTacticHeroItemController p1)
	{
		if (!(p1 == null))
		{
			if (m_selectedHeroItemCtrl != null)
			{
				m_selectedHeroItemCtrl.SetSelect(p1: false);
			}
			m_selectedHeroItemCtrl = p1;
			m_selectedHeroItemCtrl.SetSelect(p1: true);
			UpdateSelectedTacticItemInfo(p1: true);
		}
	}

	private void UpdateSelectedTacticItemInfo(bool p1)
	{
		if (m_selectedHeroItemCtrl == null || m_selectedHeroItemCtrl.TacticInfo == null)
		{
			return;
		}
		if (p1)
		{
			m_adjustTacticScrollRect.ScrollToTop();
		}
		ConfigDataSBSectActorAiTacticInfo configDataSBSectActorAiTacticInfo = null;
		foreach (SBSectFormationTacticItemController tacticItemCtrl in m_tacticItemCtrlList)
		{
			if (m_selectedHeroItemCtrl.TacticInfo.TacticId == tacticItemCtrl.TacticConfig.ID)
			{
				tacticItemCtrl.SetSelect(p1: true);
				configDataSBSectActorAiTacticInfo = tacticItemCtrl.TacticConfig;
			}
			else
			{
				tacticItemCtrl.SetSelect(p1: false);
			}
		}
		m_adjustTacticDescScrollRect.ScrollToTop();
		if (configDataSBSectActorAiTacticInfo != null)
		{
			m_adjustTacticItemDesc.text = configDataSBSectActorAiTacticInfo.Desc;
		}
	}

	private void OnClickTacticItem(SBSectFormationTacticItemController p1)
	{
		if (!(p1 == null) && m_selectedHeroItemCtrl.TacticInfo.TacticId != p1.TacticConfig.ID)
		{
			m_selectedHeroItemCtrl.TacticInfo.TacticId = p1.TacticConfig.ID;
			UpdateSelectedTacticItemInfo(p1: false);
		}
	}
}
