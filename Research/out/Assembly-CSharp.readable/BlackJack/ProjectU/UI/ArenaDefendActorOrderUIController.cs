using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class ArenaDefendActorOrderUIController : UIControllerBase
{
	private readonly List<ArenaActionOrderController> m_actionOrderItems = new List<ArenaActionOrderController>();

	private ArenaActionOrderController m_followActionOrderItem;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/ActionOrderPanel/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_actionOrderConfirmButton;

	[AutoBind("./Detail/ActionOrderPanel/HeroGroup/First/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_firstHeroGroup;

	[AutoBind("./Detail/ActionOrderPanel/HeroGroup/Second/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_secondHeroGroup;

	[AutoBind("./Detail/ActionOrderPanel/HeroGroup/Third/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_thirdHeroGroup;

	[AutoBind("./Detail/ActionOrderPanel/HeroGroup/Fourth/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_fourthHeroGroup;

	[AutoBind("./Detail/ActionOrderPanel/HeroGroup/Fifth/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_fifthHeroGroup;

	[AutoBind("./Detail/DragingActionItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_followItem;

	public IEnumerable<int> ActorActionOrders => m_actionOrderItems.Select((ArenaActionOrderController p1) => p1.CharId);

	public int ArenaBattleSceneId { get; protected set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		m_actionOrderItems.Clear();
		m_actionOrderItems.Add(GameObjectUtility.AddControllerToGameObject<ArenaActionOrderController>(m_firstHeroGroup));
		m_actionOrderItems.Add(GameObjectUtility.AddControllerToGameObject<ArenaActionOrderController>(m_secondHeroGroup));
		m_actionOrderItems.Add(GameObjectUtility.AddControllerToGameObject<ArenaActionOrderController>(m_thirdHeroGroup));
		m_actionOrderItems.Add(GameObjectUtility.AddControllerToGameObject<ArenaActionOrderController>(m_fourthHeroGroup));
		m_actionOrderItems.Add(GameObjectUtility.AddControllerToGameObject<ArenaActionOrderController>(m_fifthHeroGroup));
		for (int i = 0; i < m_actionOrderItems.Count; i++)
		{
			m_actionOrderItems.get_Item(i).Initialize(i);
			m_actionOrderItems.get_Item(i).EventOnBeginDrag += EventOnActionOrderBeginDrag;
			m_actionOrderItems.get_Item(i).EventOnEndDrag += EventOnActionOrderEndDrag;
			m_actionOrderItems.get_Item(i).EventOnDrag += EventOnActionOrderDrag;
			m_actionOrderItems.get_Item(i).EventOnDrop += EventOnActionOrderDrop;
		}
		m_followActionOrderItem = GameObjectUtility.AddControllerToGameObject<ArenaActionOrderController>(m_followItem);
		m_commonUIState.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (ArenaActionOrderController actionOrderItem in m_actionOrderItems)
		{
			actionOrderItem.EventOnBeginDrag -= EventOnActionOrderBeginDrag;
			actionOrderItem.EventOnEndDrag -= EventOnActionOrderEndDrag;
			actionOrderItem.EventOnDrag -= EventOnActionOrderDrag;
			actionOrderItem.EventOnDrop -= EventOnActionOrderDrop;
			actionOrderItem.Clear();
		}
		m_actionOrderItems.Clear();
	}

	public void UpdateInfo(int p1, List<int> p2)
	{
		ArenaBattleSceneId = p1;
		ShowOrHideMainPanel(p1: true);
		UpdateActionOrderPanel(p2);
	}

	public void ShowOrHideMainPanel(bool p1)
	{
		m_commonUIState.SetActiveSafely(p1);
		m_commonUIState.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		ShowOrHideMainPanel(p1: false);
	}

	private void UpdateActionOrderPanel(List<int> p1)
	{
		for (int i = 0; i < m_actionOrderItems.Count; i++)
		{
			m_actionOrderItems.get_Item(i).UpdateView((i < p1.Count) ? p1.get_Item(i) : 0);
		}
	}

	private void EventOnActionOrderBeginDrag(ArenaActionOrderController p1, PointerEventData p2)
	{
		CreateDraggingActionOrderItem(p1.CharId, p1.Index);
	}

	private void EventOnActionOrderEndDrag(ArenaActionOrderController p1, PointerEventData p2)
	{
		DestroyDragginActionOrderItem();
	}

	private void EventOnActionOrderDrag(PointerEventData p1)
	{
		MoveDraggingActionOrderItem(p1.position);
	}

	private void EventOnActionOrderDrop(PointerEventData p1)
	{
		DropDraggingActionOrderItem(p1.position);
	}

	private void CreateDraggingActionOrderItem(int p1, int p2)
	{
		if (!(m_followActionOrderItem == null))
		{
			DestroyDragginActionOrderItem();
			m_followActionOrderItem.UpdateView(p1);
			m_followActionOrderItem.Initialize(p2);
		}
	}

	private void DestroyDragginActionOrderItem()
	{
		if (!(m_followActionOrderItem == null))
		{
			m_followActionOrderItem.Hide();
		}
	}

	private void MoveDraggingActionOrderItem(Vector2 p1)
	{
		if (!(m_followActionOrderItem == null))
		{
			Camera componentInParent = GetComponentInParent<Camera>();
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(GetComponentInParent<Canvas>().transform as RectTransform, p1, componentInParent, out var worldPoint))
			{
				worldPoint.y += 0.3f;
				m_followActionOrderItem.transform.position = worldPoint;
			}
		}
	}

	private void DropDraggingActionOrderItem(Vector2 p1)
	{
		if (m_followActionOrderItem == null)
		{
			return;
		}
		Camera componentInParent = GetComponentInParent<Camera>();
		foreach (ArenaActionOrderController actionOrderItem in m_actionOrderItems)
		{
			if (actionOrderItem.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(actionOrderItem.transform as RectTransform, p1, componentInParent) && actionOrderItem.CharId != 0)
			{
				m_actionOrderItems.get_Item(m_followActionOrderItem.Index).UpdateView(actionOrderItem.CharId);
				actionOrderItem.UpdateView(m_followActionOrderItem.CharId);
				break;
			}
		}
		DestroyDragginActionOrderItem();
	}
}
