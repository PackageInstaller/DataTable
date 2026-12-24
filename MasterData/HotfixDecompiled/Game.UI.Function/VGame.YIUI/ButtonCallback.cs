namespace VGame.YIUI
{
	public class ButtonCallback : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
	{
		private Action<PointerEventData> _onPointerDownCalled;

		private Action<PointerEventData> _onPointerClickCalled;

		private Action<PointerEventData> _onPointerUpCalled;

		public void SetOnPointerDown(Action<PointerEventData> action)
		{
			_onPointerDownCalled = action;
		}

		public void SetOnPointerClick(Action<PointerEventData> action)
		{
			_onPointerClickCalled = action;
		}

		public void SetOnPointerUp(Action<PointerEventData> action)
		{
			_onPointerUpCalled = action;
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
				Log.Info((string)("ButtonCallback OnPointerDown"));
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

		public void OnPointerClick(PointerEventData eventData)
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
				Log.Info((string)("ButtonCallback OnPointerClick"));
				Action<PointerEventData> onPointerClickCalled = _onPointerClickCalled;
				if (onPointerClickCalled == null)
				{
					action = onPointerClickCalled;
					num = 1;
				}
				else
				{
					action = onPointerClickCalled;
					num = 2;
				}
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			int num = 1;
			Action<PointerEventData> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(eventData);
					return;
				}
				Log.Info((string)("ButtonCallback OnPointerUp"));
				Action<PointerEventData> onPointerUpCalled = _onPointerUpCalled;
				if (onPointerUpCalled == null)
				{
					action = onPointerUpCalled;
					num = 0;
				}
				else
				{
					action = onPointerUpCalled;
					num = 2;
				}
			}
		}
	}
}
