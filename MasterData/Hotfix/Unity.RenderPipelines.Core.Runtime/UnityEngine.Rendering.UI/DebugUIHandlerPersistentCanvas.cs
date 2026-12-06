using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.UI;

internal class DebugUIHandlerPersistentCanvas : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public DebugUI.Value widget;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x77*/;
		}

		internal bool _003CToggle_003Eb__0(DebugUIHandlerValue x)
		{
			return x.GetWidget() == widget;
		}
	}

	public RectTransform panel;

	public RectTransform valuePrefab;

	private List<DebugUIHandlerValue> m_Items = new List<DebugUIHandlerValue>();

	internal void Toggle(DebugUI.Value widget)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals4.widget = widget;
		int num = m_Items.FindIndex((DebugUIHandlerValue x) => x.GetWidget() == CS_0024_003C_003E8__locals4.widget);
		if (num > -1)
		{
			CoreUtils.Destroy(m_Items.get_Item(num).gameObject);
			m_Items.RemoveAt(num);
			return;
		}
		GameObject gameObject = Object.Instantiate(valuePrefab, panel, worldPositionStays: false).gameObject;
		gameObject.name = CS_0024_003C_003E8__locals4.widget.displayName;
		DebugUIHandlerValue component = gameObject.GetComponent<DebugUIHandlerValue>();
		component.SetWidget(CS_0024_003C_003E8__locals4.widget);
		m_Items.Add(component);
	}

	internal void Clear()
	{
		if (m_Items == null)
		{
			return;
		}
		foreach (DebugUIHandlerValue item in m_Items)
		{
			CoreUtils.Destroy(item.gameObject);
		}
		m_Items.Clear();
	}
}
