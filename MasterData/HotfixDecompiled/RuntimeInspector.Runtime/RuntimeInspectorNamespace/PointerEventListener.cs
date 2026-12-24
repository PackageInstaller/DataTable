namespace RuntimeInspectorNamespace
{
	public class PointerEventListener : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
	{
		public delegate void PointerEvent(PointerEventData eventData);

		public event PointerEvent PointerDown;

		public event PointerEvent PointerUp;

		public event PointerEvent PointerClick;

		void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
		{
			if (PointerDown != null)
			{
				PointerDown(eventData);
			}
		}

		void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
		{
			if (PointerUp != null)
			{
				PointerUp(eventData);
			}
		}

		void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
		{
			if (PointerClick != null)
			{
				PointerClick(eventData);
			}
		}
	}
}
