using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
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
		ShowOrHideMainPanel(p1: false, p2: true);
		SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		m_followActorItem = GameObjectUtility.AddControllerToGameObject<BattleActorItemUIController>(m_dragingActionItem);
	}

	public void UpdateInfo(List<int> p1)
	{
		ShowOrHideMainPanel(p1: true);
		UpdateActionOrderPanel(p1);
	}

	public void ShowOrHideMainPanel(bool p1, bool p2 = false)
	{
		m_commonUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: true, (bool flag) =>
		{
			m_commonUIState.SetActiveSafely(p1);
		});
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		ShowOrHideMainPanel(p1: false);
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		ShowOrHideMainPanel(p1: false);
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

	private void UpdateActionOrderPanel(List<int> p1)
	{
		m_actionOrderItems.ForEach((BattleActorOrderItemUIController battleActorOrderItemUIController2) =>
		{
			battleActorOrderItemUIController2.Hide();
		});
		for (int num = 0; num < p1.Count; num++)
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
			m_actionOrderItems.get_Item(num).UpdateView(p1.get_Item(num));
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
		int p = GameStaticVar.gamePlayer._0024KKd(2);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p);
		int num = configDataSixXuanXuEntryInfo?.BaseAddDamageRate ?? 0;
		RepeatedField<ActorSign> repeatedField = configDataSixXuanXuEntryInfo?.ActorSignList;
		int num2 = 0;
		foreach (BattleActorOrderItemUIController actionOrderItem in m_actionOrderItems)
		{
			if (actionOrderItem.gameObject.activeSelf)
			{
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(actionOrderItem.BattleActionOrderUICtrl.ActorId);
				if (num <= 0 || actor == null || repeatedField == null || actor.ActorSign == ActorSign.ActorSign_Unknow || actor.ActorSign == ActorSign.ActorSign_None || !repeatedField.Contains(actor.ActorSign))
				{
					num2 = 0;
					m_actionDamageRates.Add(1f);
					actionOrderItem.SetDamageRate(1f);
				}
				else
				{
					float num3 = 1f + (float)(num2 * num) / 10000f;
					m_actionDamageRates.Add(num3);
					actionOrderItem.SetDamageRate(num3);
					num2++;
				}
			}
		}
	}

	private void EventOnActionOrderBeginDrag(int p1, int p2, PointerEventData p3)
	{
		CreateDraggingActionOrderItem(p1, p2);
	}

	private void EventOnActionOrderEndDrag(PointerEventData p1)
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
		if (!(m_followActorItem == null))
		{
			DestroyDragginActionOrderItem();
			m_followActorItem.UpdateView(p1);
			m_followActorItem.Initialize(p2);
		}
	}

	private void DestroyDragginActionOrderItem()
	{
		if (!(m_followActorItem == null) && m_followActorItem.IsValid)
		{
			m_followActorItem.Hide();
		}
	}

	private void MoveDraggingActionOrderItem(Vector2 p1)
	{
		if (!(m_followActorItem == null) && m_followActorItem.IsValid)
		{
			Camera componentInParent = GetComponentInParent<Camera>();
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(GetComponentInParent<Canvas>().transform as RectTransform, p1, componentInParent, out var worldPoint))
			{
				worldPoint.y += 0.3f;
				m_followActorItem.transform.position = worldPoint;
			}
		}
	}

	private void DropDraggingActionOrderItem(Vector2 p1)
	{
		if (m_followActorItem == null || !m_followActorItem.IsValid)
		{
			return;
		}
		Camera componentInParent = GetComponentInParent<Camera>();
		foreach (BattleActorOrderItemUIController actionOrderItem in m_actionOrderItems)
		{
			if (actionOrderItem.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(actionOrderItem.transform as RectTransform, p1, componentInParent) && actionOrderItem.BattleActionOrderUICtrl.ActorId != 0)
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
