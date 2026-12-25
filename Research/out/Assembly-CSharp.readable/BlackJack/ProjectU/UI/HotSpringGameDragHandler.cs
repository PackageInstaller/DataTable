using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameDragHandler : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public List<RaycastResult> m_tempRaycastResults = new List<RaycastResult>();

	public HotSpringGameDragItem m_dragItem;

	public GameInstance m_gameInstance;

	public bool m_isTeaCup;

	public HotSpringGameWishType m_wishType;

	public TeaCup.TeaType m_teaType;

	public List<GameObject> m_teaBowlObjRefList;

	public void Init(HotSpringGameDragItem p1, HotSpringGameWishType p2, GameInstance p3, bool p4, TeaCup.TeaType p5, List<GameObject> p6 = null)
	{
		m_dragItem = p1;
		m_wishType = p2;
		m_isTeaCup = p4;
		m_gameInstance = p3;
		m_teaType = p5;
		m_teaBowlObjRefList = p6;
	}

	public void OnDrag(PointerEventData p1)
	{
		if (CanDrag())
		{
			m_dragItem.SetRectPosition(GetCurrentTouchPosition());
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (CanDrag())
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.HotSpringGameDragItemBegin, this);
			m_dragItem.SetActiveSafely(p2: true);
			TeaCup.TeaType p2 = (m_isTeaCup ? m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_finishTeaCup.m_teaType : m_teaType);
			m_dragItem.RefreshUI(m_wishType, p2, m_isTeaCup);
			m_dragItem.SetRectPosition(GetCurrentTouchPosition());
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (CanDrag())
		{
			DragEndInternal(p1);
			Singleton<EventManager>.Instance._0024BOb(EventID.HotSpringGameDragItemEnd, this);
		}
	}

	private void DragEndInternal(PointerEventData p1)
	{
		m_dragItem.SetActiveSafely(p2: false);
		Vector3 currentTouchPosition = GetCurrentTouchPosition();
		if (m_wishType == HotSpringGameWishType.HotSpringGameWishType_Tea && !m_isTeaCup)
		{
			if (m_teaBowlObjRefList == null)
			{
				Debug.LogError("m_teaBowlObjRefList==null");
				return;
			}
			List<RaycastResult> tempRaycastResults = m_tempRaycastResults;
			tempRaycastResults.Clear();
			EventSystem.current.RaycastAll(p1, tempRaycastResults);
			{
				foreach (RaycastResult item in tempRaycastResults)
				{
					foreach (GameObject teaBowlObjRef in m_teaBowlObjRefList)
					{
						if (item.gameObject == teaBowlObjRef)
						{
							Command command = CreateCommandOnDragEnd(null);
							if (command != null)
							{
								m_gameInstance._0024Wxc(command);
							}
							return;
						}
					}
				}
				return;
			}
		}
		HotSpringGameActor hotSpringGameActor = HotSpringGameSceneTask.Instance.RaycastFindActor(currentTouchPosition);
		if ((bool)hotSpringGameActor)
		{
			Command command2 = CreateCommandOnDragEnd(hotSpringGameActor);
			if (command2 != null)
			{
				m_gameInstance._0024Wxc(command2);
			}
		}
	}

	public bool CanDrag()
	{
		if (m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			return false;
		}
		if (!m_isTeaCup)
		{
			return true;
		}
		if (m_wishType != HotSpringGameWishType.HotSpringGameWishType_Tea)
		{
			return true;
		}
		return m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_finishTeaCup != null;
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.mousePosition;
	}

	public Command CreateCommandOnDragEnd(HotSpringGameActor p1)
	{
		if (!m_isTeaCup && m_wishType == HotSpringGameWishType.HotSpringGameWishType_Tea)
		{
			PutTeaToTeaBowl putTeaToTeaBowl = m_gameInstance._0024Uxc<PutTeaToTeaBowl>();
			putTeaToTeaBowl.m_teaType = m_teaType;
			return putTeaToTeaBowl;
		}
		if (!p1)
		{
			Debug.LogError("actor 为空");
			return null;
		}
		if (m_isTeaCup)
		{
			if (m_wishType != HotSpringGameWishType.HotSpringGameWishType_Tea)
			{
				Debug.LogError($"是茶杯类型 但不是茶愿望 错误 wishType:{m_wishType} teaType:{m_teaType}");
				return null;
			}
			PutTeaToActorFromTeaBowl putTeaToActorFromTeaBowl = m_gameInstance._0024Uxc<PutTeaToActorFromTeaBowl>();
			putTeaToActorFromTeaBowl.m_charId = p1.m_charIdInHotSpringRoleInfo;
			return putTeaToActorFromTeaBowl;
		}
		switch (m_wishType)
		{
		case HotSpringGameWishType.HotSpringGameWishType_Flower:
		{
			PutFlowerToActor putFlowerToActor = m_gameInstance._0024Uxc<PutFlowerToActor>();
			putFlowerToActor.m_charId = p1.m_charIdInHotSpringRoleInfo;
			return putFlowerToActor;
		}
		case HotSpringGameWishType.HotSpringGameWishType_Towel:
		{
			PutTowelToActor putTowelToActor = m_gameInstance._0024Uxc<PutTowelToActor>();
			putTowelToActor.m_charId = p1.m_charIdInHotSpringRoleInfo;
			return putTowelToActor;
		}
		case HotSpringGameWishType.HotSpringGameWishType_ZaoDou:
		{
			PutZaoDouToActor putZaoDouToActor = m_gameInstance._0024Uxc<PutZaoDouToActor>();
			putZaoDouToActor.m_charId = p1.m_charIdInHotSpringRoleInfo;
			return putZaoDouToActor;
		}
		default:
			Debug.LogError($"未知的 wishType:{m_wishType}");
			return null;
		}
	}
}
