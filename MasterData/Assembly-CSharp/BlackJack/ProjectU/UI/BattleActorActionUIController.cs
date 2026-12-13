using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BattleActorActionUIController : UIControllerBase
{
	private readonly List<BattleActorOrderItemUIController> m_actionOrderItems = new List<BattleActorOrderItemUIController>();

	private List<float> m_actionDamageRates;

	private BattleActorItemUIController m_followActorItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/ActionOrderPanel/HeroGroup/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_conditionContent;

	[AutoBind("./Detail/ActionOrderPanel/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_confirmButton;

	[AutoBind("./Detail/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_heroItem;

	[AutoBind("./Detail/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_dragingActionItem;

	public event Action<List<int>> EventOnConfirmButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ShowOrHideMainPanel(false, true);
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		m_followActorItem = GameObjectUtility.AddControllerToGameObject<BattleActorItemUIController>(m_dragingActionItem);
	}

	public void UpdateInfo(List<int> _1)
	{
		ShowOrHideMainPanel(true, false);
		UpdateActionOrderPanel(_1);
	}

	public void ShowOrHideMainPanel(bool _1, bool _1 = false)
	{
		m_commonUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1: true, delegate
		{
			m_commonUIState.SetActiveSafely(_1);
		});
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		ShowOrHideMainPanel(false, false);
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		ShowOrHideMainPanel(false, false);
		if (EventOnConfirmButtonClick == null)
		{
			return;
		}
		List<int> actors = new List<int>();
		m_actionOrderItems.ForEach((BattleActorOrderItemUIController battleActorOrderItemUIController) =>
		{
			if (battleActorOrderItemUIController.BattleActionOrderUICtrl.ActorId != 0)
			{
				actors.Add(battleActorOrderItemUIController.BattleActionOrderUICtrl.ActorId);
			}
		});
		EventOnConfirmButtonClick(actors);
	}

	private void UpdateActionOrderPanel(List<int> _1)
	{
		m_actionOrderItems.ForEach((BattleActorOrderItemUIController battleActorOrderItemUIController2) =>
		{
			battleActorOrderItemUIController2.Hide();
		});
		for (int num = 0; num < _1.Count; num++)
		{
			if (m_actionOrderItems.Count <= num)
			{
				BattleActorOrderItemUIController battleActorOrderItemUIController = GameObjectUtility.AddControllerToGameObject<BattleActorOrderItemUIController>(GameObjectInstanteUtil.Instantiate(m_heroItem, m_conditionContent));
				battleActorOrderItemUIController.Initialize(num);
				battleActorOrderItemUIController.BattleActionOrderUICtrl.EventOnBeginDrag += EventOnActionOrderBeginDrag;
				battleActorOrderItemUIController.BattleActionOrderUICtrl.EventOnEndDrag += EventOnActionOrderEndDrag;
				battleActorOrderItemUIController.BattleActionOrderUICtrl.EventOnDrag += EventOnActionOrderDrag;
				battleActorOrderItemUIController.BattleActionOrderUICtrl.EventOnDrop += EventOnActionOrderDrop;
				m_actionOrderItems.Add(battleActorOrderItemUIController);
			}
			m_actionOrderItems.get_Item(num).UpdateView(_1.get_Item(num));
		}
		UpdateActionDamageRates();
	}

	private void UpdateActionDamageRates()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_SixXuanXu)
		{
			return;
		}
		if (m_actionDamageRates == null)
		{
			m_actionDamageRates = new List<float>();
		}
		m_actionDamageRates.Clear();
		int num = GameStaticVar.gamePlayer._0024IJd(2);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(num);
		int num2 = configDataSixXuanXuEntryInfo?.BaseAddDamageRate ?? 0;
		ActorSign actorSign = configDataSixXuanXuEntryInfo?.ActorSign ?? ActorSign.ActorSign_None;
		int num3 = 0;
		foreach (BattleActorOrderItemUIController actionOrderItem in m_actionOrderItems)
		{
			if (actionOrderItem.gameObject.activeSelf)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(actionOrderItem.BattleActionOrderUICtrl.ActorId);
				if (num2 <= 0 || actor == null || actorSign == ActorSign.ActorSign_Unknow || actorSign == ActorSign.ActorSign_None || actor.ActorSign != actorSign)
				{
					num3 = 0;
					m_actionDamageRates.Add(1f);
					actionOrderItem.SetDamageRate(1f);
				}
				else
				{
					float num4 = 1f + (float)(num3 * num2) / 10000f;
					m_actionDamageRates.Add(num4);
					actionOrderItem.SetDamageRate(num4);
					num3++;
				}
			}
		}
	}

	private void EventOnActionOrderBeginDrag(int _1, int _1, PointerEventData _1)
	{
		CreateDraggingActionOrderItem(_1, _1);
	}

	private void EventOnActionOrderEndDrag(PointerEventData _1)
	{
		DestroyDragginActionOrderItem();
	}

	private void EventOnActionOrderDrag(PointerEventData _1)
	{
		MoveDraggingActionOrderItem(_1.position);
	}

	private void EventOnActionOrderDrop(PointerEventData _1)
	{
		DropDraggingActionOrderItem(_1.position);
	}

	private void CreateDraggingActionOrderItem(int _1, int _1)
	{
		if (!(m_followActorItem == null))
		{
			DestroyDragginActionOrderItem();
			m_followActorItem.UpdateView(_1);
			m_followActorItem.Initialize(_1);
		}
	}

	private void DestroyDragginActionOrderItem()
	{
		if (!(m_followActorItem == null) && m_followActorItem.IsValid)
		{
			m_followActorItem.Hide();
		}
	}

	private void MoveDraggingActionOrderItem(Vector2 _1)
	{
		if (!(m_followActorItem == null) && m_followActorItem.IsValid)
		{
			Camera componentInParent = GetComponentInParent<Camera>();
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(GetComponentInParent<Canvas>().transform as RectTransform, _1, componentInParent, out var worldPoint))
			{
				worldPoint.y += 0.3f;
				m_followActorItem.transform.position = worldPoint;
			}
		}
	}

	private void DropDraggingActionOrderItem(Vector2 _1)
	{
		if (m_followActorItem == null || !m_followActorItem.IsValid)
		{
			return;
		}
		Camera componentInParent = GetComponentInParent<Camera>();
		foreach (BattleActorOrderItemUIController actionOrderItem in m_actionOrderItems)
		{
			if (actionOrderItem.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(actionOrderItem.transform as RectTransform, _1, componentInParent) && actionOrderItem.BattleActionOrderUICtrl.ActorId != 0)
			{
				m_actionOrderItems.get_Item(m_followActorItem.Index).UpdateView(actionOrderItem.BattleActionOrderUICtrl.ActorId);
				actionOrderItem.UpdateView(m_followActorItem.ActorId);
				break;
			}
		}
		UpdateActionDamageRates();
		DestroyDragginActionOrderItem();
	}
}
