namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerContainer : MonoBehaviour
	{
		[SerializeField]
		public RectTransform contentHolder;

		internal DebugUIHandlerWidget GetFirstItem()
		{
			if (WrappersManagerImpl.IsPatched(1850))
			{
				return WrappersManagerImpl.GetPatch(1850).__Gen_Wrap_258(this);
			}
			if (contentHolder.childCount == 0)
			{
				return null;
			}
			List<DebugUIHandlerWidget> activeChildren = GetActiveChildren();
			if (activeChildren.Count == 0)
			{
				return null;
			}
			return activeChildren[0];
		}

		internal DebugUIHandlerWidget GetLastItem()
		{
			if (WrappersManagerImpl.IsPatched(1844))
			{
				return WrappersManagerImpl.GetPatch(1844).__Gen_Wrap_258(this);
			}
			if (contentHolder.childCount == 0)
			{
				return null;
			}
			List<DebugUIHandlerWidget> activeChildren = GetActiveChildren();
			if (activeChildren.Count == 0)
			{
				return null;
			}
			return activeChildren[activeChildren.Count - 1];
		}

		internal bool IsDirectChild(DebugUIHandlerWidget widget)
		{
			if (WrappersManagerImpl.IsPatched(1840))
			{
				return WrappersManagerImpl.GetPatch(1840).__Gen_Wrap_60(this, widget);
			}
			DebugUIHandlerWidget widget2 = widget;
			if (contentHolder.childCount == 0)
			{
				return false;
			}
			return Enumerable.Count(GetActiveChildren(), (DebugUIHandlerWidget x) => x == widget2) > 0;
		}

		private List<DebugUIHandlerWidget> GetActiveChildren()
		{
			if (WrappersManagerImpl.IsPatched(1843))
			{
				return WrappersManagerImpl.GetPatch(1843).__Gen_Wrap_693(this);
			}
			List<DebugUIHandlerWidget> list = new List<DebugUIHandlerWidget>();
			foreach (Transform item in contentHolder)
			{
				if (item.gameObject.activeInHierarchy)
				{
					DebugUIHandlerWidget component = item.GetComponent<DebugUIHandlerWidget>();
					if (component != null)
					{
						list.Add(component);
					}
				}
			}
			return list;
		}
	}
}
