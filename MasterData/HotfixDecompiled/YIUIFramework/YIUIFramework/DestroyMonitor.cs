namespace YIUIFramework
{
	public class DestroyMonitor : MonoBehaviour
	{
		private List<Action> _destroyCallbacks = new List<Action>();

		public void AddDestroyCallback(Action callback)
		{
			if (WrappersManagerImpl.IsPatched(1561))
			{
				WrappersManagerImpl.GetPatch(1561).__Gen_Wrap_12(this, callback);
			}
			else if (callback != null)
			{
				_destroyCallbacks.Add(callback);
			}
		}

		public void RemoveDestroyCallback(Action callback)
		{
			if (WrappersManagerImpl.IsPatched(1562))
			{
				WrappersManagerImpl.GetPatch(1562).__Gen_Wrap_12(this, callback);
			}
			else if (callback != null)
			{
				_destroyCallbacks.Remove(callback);
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1563))
			{
				WrappersManagerImpl.GetPatch(1563).__Gen_Wrap_11(this);
				return;
			}
			for (int num = _destroyCallbacks.Count - 1; num >= 0; num--)
			{
				_destroyCallbacks[num]?.Invoke();
			}
			_destroyCallbacks.Clear();
		}

		public static DestroyMonitor GetOrAdd(GameObject targetObject)
		{
			if (WrappersManagerImpl.IsPatched(1564))
			{
				return WrappersManagerImpl.GetPatch(1564).__Gen_Wrap_285(targetObject);
			}
			if (targetObject == null)
			{
				return null;
			}
			DestroyMonitor destroyMonitor = targetObject.GetComponent<DestroyMonitor>();
			if (destroyMonitor == null)
			{
				destroyMonitor = targetObject.AddComponent<DestroyMonitor>();
			}
			return destroyMonitor;
		}
	}
}
