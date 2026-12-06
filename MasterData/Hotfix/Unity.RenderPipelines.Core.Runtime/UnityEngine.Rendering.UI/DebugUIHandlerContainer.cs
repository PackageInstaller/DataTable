using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerContainer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public DebugUIHandlerWidget widget;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x77*/;
		}

		internal bool _003CIsDirectChild_003Eb__0(DebugUIHandlerWidget x)
		{
			return x == widget;
		}
	}

	[SerializeField]
	public RectTransform contentHolder;

	internal DebugUIHandlerWidget GetFirstItem()
	{
		if (contentHolder.childCount == 0)
		{
			return null;
		}
		List<DebugUIHandlerWidget> activeChildren = GetActiveChildren();
		if (activeChildren.Count == 0)
		{
			return null;
		}
		return activeChildren.get_Item(0);
	}

	internal DebugUIHandlerWidget GetLastItem()
	{
		if (contentHolder.childCount == 0)
		{
			return null;
		}
		List<DebugUIHandlerWidget> activeChildren = GetActiveChildren();
		if (activeChildren.Count == 0)
		{
			return null;
		}
		return activeChildren.get_Item(activeChildren.Count - 1);
	}

	internal bool IsDirectChild(DebugUIHandlerWidget widget)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals2.widget = widget;
		if (contentHolder.childCount == 0)
		{
			return false;
		}
		return Enumerable.Count(GetActiveChildren(), (DebugUIHandlerWidget x) => x == CS_0024_003C_003E8__locals2.widget) > 0;
	}

	private List<DebugUIHandlerWidget> GetActiveChildren()
	{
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
