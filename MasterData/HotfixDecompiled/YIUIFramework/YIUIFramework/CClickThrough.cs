namespace YIUIFramework
{
	[AddComponentMenu("YIUI/CClickThrough")]
	public class CClickThrough : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		private Action _action;

		private int _maxPassThroughCount = 2;

		private List<RaycastResult> results = new List<RaycastResult>();

		public void Init(Action action, int maxPassThroughCount = 2)
		{
			if (WrappersManagerImpl.IsPatched(1480))
			{
				WrappersManagerImpl.GetPatch(1480).__Gen_Wrap_184(this, action, maxPassThroughCount);
				return;
			}
			_action = action;
			_maxPassThroughCount = maxPassThroughCount;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1481))
			{
				WrappersManagerImpl.GetPatch(1481).__Gen_Wrap_12(this, eventData);
				return;
			}
			results.Clear();
			UnityEngine.EventSystems.EventSystem.current.RaycastAll(eventData, results);
			int num = 0;
			_action?.Invoke();
			foreach (RaycastResult result in results)
			{
				ExecuteEvents.Execute(result.gameObject, eventData, ExecuteEvents.pointerClickHandler);
				num++;
				if (num == _maxPassThroughCount)
				{
					break;
				}
			}
		}
	}
}
