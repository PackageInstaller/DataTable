namespace YIUIFramework
{
	public class UIDoubleClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler
	{
		[Header("双击配置")]
		[Tooltip("双击最大时间间隔（秒）")]
		public float doubleClickInterval = 0.3f;

		[Header("事件回调")]
		public UnityEvent onSingleClick;

		public UnityEvent onDoubleClick;

		private float _lastClickTime;

		private int _clickCount;

		private Vector2 pointerDownPos;

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2728))
			{
				WrappersManagerImpl.GetPatch(2728).__Gen_Wrap_12(this, eventData);
			}
			else if (!(Vector2.Distance(eventData.position, pointerDownPos) >= 10f))
			{
				float time = Time.time;
				float num = time - _lastClickTime;
				_clickCount++;
				_lastClickTime = time;
				if (_clickCount == 2 && num <= doubleClickInterval)
				{
					onDoubleClick?.Invoke();
					_clickCount = 0;
					CancelInvoke("OnSingleClickDelay");
				}
				else if (_clickCount == 1)
				{
					Invoke("OnSingleClickDelay", doubleClickInterval);
				}
			}
		}

		private void OnSingleClickDelay()
		{
			if (WrappersManagerImpl.IsPatched(2729))
			{
				WrappersManagerImpl.GetPatch(2729).__Gen_Wrap_11(this);
			}
			else if (_clickCount == 1)
			{
				onSingleClick?.Invoke();
				_clickCount = 0;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2730))
			{
				WrappersManagerImpl.GetPatch(2730).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				pointerDownPos = eventData.position;
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2731))
			{
				WrappersManagerImpl.GetPatch(2731).__Gen_Wrap_11(this);
			}
			else
			{
				CancelInvoke("OnSingleClickDelay");
			}
		}
	}
}
