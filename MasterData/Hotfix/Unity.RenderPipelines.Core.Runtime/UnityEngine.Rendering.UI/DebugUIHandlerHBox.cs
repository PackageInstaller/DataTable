namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerHBox : DebugUIHandlerWidget
{
	private DebugUIHandlerContainer m_Container;

	internal override void SetWidget(DebugUI.Widget widget)
	{
		base.SetWidget(widget);
		m_Container = GetComponent<DebugUIHandlerContainer>();
	}

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
	{
		if (!fromNext && !m_Container.IsDirectChild(previous))
		{
			DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
			DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
			return true;
		}
		return false;
	}

	public override DebugUIHandlerWidget Next()
	{
		if (m_Container == null)
		{
			return base.Next();
		}
		DebugUIHandlerWidget firstItem = m_Container.GetFirstItem();
		if (firstItem == null)
		{
			return base.Next();
		}
		return firstItem;
	}

	public DebugUIHandlerHBox()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
