namespace YIUIFramework
{
	public class UIDoubleClickOnly : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public float doubleClickInterval = 0.3f;

		public UnityEvent onDoubleClick;

		private float _lastClickTime;

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2732))
			{
				WrappersManagerImpl.GetPatch(2732).__Gen_Wrap_12(this, eventData);
				return;
			}
			if (Time.time - _lastClickTime <= doubleClickInterval)
			{
				onDoubleClick?.Invoke();
			}
			_lastClickTime = Time.time;
		}
	}
}
