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

	public void Init(HotSpringGameDragItem _1, HotSpringGameWishType _1, GameInstance _1, bool _1, TeaCup.TeaType _1, List<GameObject> _1 = null)
	{
		m_dragItem = _1;
		m_wishType = _1;
		m_isTeaCup = _1;
		m_gameInstance = _1;
		m_teaType = _1;
		m_teaBowlObjRefList = _1;
	}

	public void OnDrag(PointerEventData _1)
	{
		if (CanDrag())
		{
			m_dragItem.SetRectPosition(GetCurrentTouchPosition());
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (CanDrag())
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.HotSpringGameDragItemBegin, this);
			m_dragItem.SetActiveSafely(_1: true);
			TeaCup.TeaType teaType = (m_isTeaCup ? m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_finishTeaCup.m_teaType : m_teaType);
			m_dragItem.RefreshUI(m_wishType, teaType, m_isTeaCup);
			m_dragItem.SetRectPosition(GetCurrentTouchPosition());
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (CanDrag())
		{
			DragEndInternal(_1);
			Singleton<EventManager>.Instance._0024sNb(EventID.HotSpringGameDragItemEnd, this);
		}
	}

	private void DragEndInternal(PointerEventData _1)
	{
		m_dragItem.SetActiveSafely(_1: false);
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
			EventSystem.current.RaycastAll(_1, tempRaycastResults);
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
								m_gameInstance._0024Fsc(command);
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
				m_gameInstance._0024Fsc(command2);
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
		return Input.GetTouch(0).position;
	}

	public Command CreateCommandOnDragEnd(HotSpringGameActor _1)
	{
		if (!m_isTeaCup && m_wishType == HotSpringGameWishType.HotSpringGameWishType_Tea)
		{
			PutTeaToTeaBowl putTeaToTeaBowl = m_gameInstance._0024Dsc<PutTeaToTeaBowl>();
			putTeaToTeaBowl.m_teaType = m_teaType;
			return putTeaToTeaBowl;
		}
		if (!_1)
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
			PutTeaToActorFromTeaBowl putTeaToActorFromTeaBowl = m_gameInstance._0024Dsc<PutTeaToActorFromTeaBowl>();
			putTeaToActorFromTeaBowl.m_charId = _1.m_charIdInHotSpringRoleInfo;
			return putTeaToActorFromTeaBowl;
		}
		switch (m_wishType)
		{
		case HotSpringGameWishType.HotSpringGameWishType_Flower:
		{
			PutFlowerToActor putFlowerToActor = m_gameInstance._0024Dsc<PutFlowerToActor>();
			putFlowerToActor.m_charId = _1.m_charIdInHotSpringRoleInfo;
			return putFlowerToActor;
		}
		case HotSpringGameWishType.HotSpringGameWishType_Towel:
		{
			PutTowelToActor putTowelToActor = m_gameInstance._0024Dsc<PutTowelToActor>();
			putTowelToActor.m_charId = _1.m_charIdInHotSpringRoleInfo;
			return putTowelToActor;
		}
		case HotSpringGameWishType.HotSpringGameWishType_ZaoDou:
		{
			PutZaoDouToActor putZaoDouToActor = m_gameInstance._0024Dsc<PutZaoDouToActor>();
			putZaoDouToActor.m_charId = _1.m_charIdInHotSpringRoleInfo;
			return putZaoDouToActor;
		}
		default:
			Debug.LogError($"未知的 wishType:{m_wishType}");
			return null;
		}
	}
}
