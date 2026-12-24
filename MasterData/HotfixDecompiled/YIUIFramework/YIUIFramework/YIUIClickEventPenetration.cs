namespace YIUIFramework
{
	[AddComponentMenu("YIUIFramework/Widget/点击穿透 【YIUIClickEventPenetration】")]
	public class YIUIClickEventPenetration : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
	{
		public bool Down = true;

		public bool Up = true;

		public bool Click = true;

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2737))
			{
				WrappersManagerImpl.GetPatch(2737).__Gen_Wrap_12(this, eventData);
			}
			else if (Down)
			{
				PassEvent(eventData, ExecuteEvents.pointerDownHandler);
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2738))
			{
				WrappersManagerImpl.GetPatch(2738).__Gen_Wrap_12(this, eventData);
			}
			else if (Up)
			{
				PassEvent(eventData, ExecuteEvents.pointerUpHandler);
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2739))
			{
				WrappersManagerImpl.GetPatch(2739).__Gen_Wrap_12(this, eventData);
			}
			else if (Click)
			{
				PassEvent(eventData, ExecuteEvents.pointerClickHandler);
			}
		}

		private void PassEvent<T>(PointerEventData pointerEventData, ExecuteEvents.EventFunction<T> eventFunction) where T : IEventSystemHandler
		{
			List<RaycastResult> list = new List<RaycastResult>();
			UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerEventData, list);
			GameObject gameObject = null;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].gameObject == base.gameObject)
				{
					if (i + 1 < list.Count)
					{
						gameObject = list[i + 1].gameObject;
					}
					break;
				}
			}
			if (gameObject != null && gameObject != base.gameObject)
			{
				ExecuteEvents.ExecuteHierarchy(gameObject, pointerEventData, eventFunction);
			}
		}
	}
}
