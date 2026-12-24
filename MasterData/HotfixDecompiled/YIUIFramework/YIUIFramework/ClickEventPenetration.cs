namespace YIUIFramework
{
	public class ClickEventPenetration : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		private Func<GameObject, bool> _disPatcherConfirm;

		private readonly List<Transform> _blockRoots = new List<Transform>(2);

		private bool eventPenetration = true;

		private int _penetrationLayer = 1;

		private static List<RaycastResult> raycastResults = new List<RaycastResult>();

		public void SetEventPenetration(bool value)
		{
			if (WrappersManagerImpl.IsPatched(2240))
			{
				WrappersManagerImpl.GetPatch(2240).__Gen_Wrap_22(this, value);
			}
			else
			{
				eventPenetration = value;
			}
		}

		public void SetPenetrationLayer(int layer = 1)
		{
			if (WrappersManagerImpl.IsPatched(2241))
			{
				WrappersManagerImpl.GetPatch(2241).__Gen_Wrap_18(this, layer);
			}
			else
			{
				_penetrationLayer = layer;
			}
		}

		public void SetDisPatcherConfirm(Func<GameObject, bool> disPatcherConfirm)
		{
			if (WrappersManagerImpl.IsPatched(2242))
			{
				WrappersManagerImpl.GetPatch(2242).__Gen_Wrap_12(this, disPatcherConfirm);
			}
			else
			{
				_disPatcherConfirm = disPatcherConfirm;
			}
		}

		public void SetBlockRoot(Transform root)
		{
			if (WrappersManagerImpl.IsPatched(2243))
			{
				WrappersManagerImpl.GetPatch(2243).__Gen_Wrap_12(this, root);
				return;
			}
			_blockRoots.Clear();
			if (root != null)
			{
				_blockRoots.Add(root);
			}
		}

		public void AddBlockRoot(Transform root)
		{
			if (WrappersManagerImpl.IsPatched(2244))
			{
				WrappersManagerImpl.GetPatch(2244).__Gen_Wrap_12(this, root);
			}
			else if (!(root == null))
			{
				_blockRoots.Add(root);
			}
		}

		public void ClearBlockRoots()
		{
			if (WrappersManagerImpl.IsPatched(2245))
			{
				WrappersManagerImpl.GetPatch(2245).__Gen_Wrap_11(this);
			}
			else
			{
				_blockRoots.Clear();
			}
		}

		private bool IsBlocked(GameObject target)
		{
			if (WrappersManagerImpl.IsPatched(2246))
			{
				return WrappersManagerImpl.GetPatch(2246).__Gen_Wrap_226(this, target);
			}
			for (int i = 0; i < _blockRoots.Count; i++)
			{
				Transform transform = _blockRoots[i];
				if (!(transform == null) && target.transform.IsChildOf(transform))
				{
					return true;
				}
			}
			return false;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2247))
			{
				WrappersManagerImpl.GetPatch(2247).__Gen_Wrap_12(this, eventData);
			}
			else if (eventPenetration)
			{
				PassEvent(eventData, ExecuteEvents.pointerClickHandler);
			}
		}

		private void PassEvent<T>(PointerEventData pointerEventData, ExecuteEvents.EventFunction<T> eventFunction) where T : IEventSystemHandler
		{
			if (_penetrationLayer <= 0)
			{
				return;
			}
			UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerEventData, raycastResults);
			int num = 0;
			for (int i = 0; i < raycastResults.Count; i++)
			{
				GameObject gameObject = raycastResults[i].gameObject;
				if (gameObject == null || gameObject == base.gameObject)
				{
					continue;
				}
				if (IsBlocked(gameObject))
				{
					num++;
				}
				else if (!ConfirmDispatch(gameObject))
				{
					if (num >= _penetrationLayer)
					{
						break;
					}
					ExecuteEvents.Execute(gameObject, pointerEventData, eventFunction);
					num++;
				}
			}
		}

		private bool ConfirmDispatch(GameObject target)
		{
			if (WrappersManagerImpl.IsPatched(2248))
			{
				return WrappersManagerImpl.GetPatch(2248).__Gen_Wrap_226(this, target);
			}
			if (_disPatcherConfirm == null)
			{
				return false;
			}
			Delegate[] invocationList = _disPatcherConfirm.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				Func<GameObject, bool> func = (Func<GameObject, bool>)invocationList[i];
				if (func != null && func(target))
				{
					return true;
				}
			}
			return false;
		}
	}
}
