namespace VGame.YIUI
{
	public class DragCallback : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerDownHandler
	{
		private Action<PointerEventData> _onBeginDragCalled;

		private Action<PointerEventData> _onDragCalled;

		private Action<PointerEventData> _onEndDragCalled;

		private Action<PointerEventData> _onDropCalled;

		private Action<PointerEventData> _onPointerDownCalled;

		public void OnBeginDrag(PointerEventData eventData)
		{
			int num = 0;
			Action<PointerEventData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(eventData);
					return;
				}
				Action<PointerEventData> onBeginDragCalled = _onBeginDragCalled;
				if (onBeginDragCalled == null)
				{
					action = onBeginDragCalled;
					num = 1;
				}
				else
				{
					action = onBeginDragCalled;
					num = 2;
				}
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			int num = 1;
			Action<PointerEventData> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(eventData);
					return;
				}
				Action<PointerEventData> onDragCalled = _onDragCalled;
				if (onDragCalled == null)
				{
					action = onDragCalled;
					num = 2;
				}
				else
				{
					action = onDragCalled;
					num = 0;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			int num = 2;
			Action<PointerEventData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(eventData);
					return;
				}
				Action<PointerEventData> onEndDragCalled = _onEndDragCalled;
				if (onEndDragCalled == null)
				{
					action = onEndDragCalled;
					num = 1;
				}
				else
				{
					action = onEndDragCalled;
					num = 0;
				}
			}
		}

		public void OnDrop(PointerEventData eventData)
		{
			int num = 2;
			Action<PointerEventData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(eventData);
					return;
				}
				Action<PointerEventData> onDropCalled = _onDropCalled;
				if (onDropCalled == null)
				{
					action = onDropCalled;
					num = 1;
				}
				else
				{
					action = onDropCalled;
					num = 0;
				}
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			int num = 2;
			Action<PointerEventData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(eventData);
					return;
				}
				Action<PointerEventData> onPointerDownCalled = _onPointerDownCalled;
				if (onPointerDownCalled == null)
				{
					action = onPointerDownCalled;
					num = 1;
				}
				else
				{
					action = onPointerDownCalled;
					num = 0;
				}
			}
		}

		public void SetOnDrag(Action<PointerEventData> onDrag)
		{
			_onDragCalled = onDrag;
		}

		public void SetOnBeginDrag(Action<PointerEventData> onBeginDrag)
		{
			_onBeginDragCalled = onBeginDrag;
		}

		public void SetOnEndDrag(Action<PointerEventData> onEndDrag)
		{
			_onEndDragCalled = onEndDrag;
		}

		public void SetOnDrop(Action<PointerEventData> onDrop)
		{
			_onDropCalled = onDrop;
		}

		public void SetOnPointerDown(Action<PointerEventData> onPointerDown)
		{
			_onPointerDownCalled = onPointerDown;
		}
	}
}
