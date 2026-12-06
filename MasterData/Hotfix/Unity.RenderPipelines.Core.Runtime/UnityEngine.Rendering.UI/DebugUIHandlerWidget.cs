using System;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerWidget : MonoBehaviour
{
	[HideInInspector]
	public Color colorDefault = new Color(0.8f, 0.8f, 0.8f, 1f);

	[HideInInspector]
	public Color colorSelected = new Color(0.25f, 0.65f, 0.8f, 1f);

	protected DebugUI.Widget m_Widget;

	public DebugUIHandlerWidget parentUIHandler { get; set; }

	public DebugUIHandlerWidget previousUIHandler { get; set; }

	public DebugUIHandlerWidget nextUIHandler { get; set; }

	protected virtual void OnEnable()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	internal virtual void SetWidget(DebugUI.Widget widget)
	{
		m_Widget = widget;
	}

	internal DebugUI.Widget GetWidget()
	{
		return m_Widget;
	}

	protected T CastWidget<T>() where T : DebugUI.Widget
	{
		T val = m_Widget as T;
		string text = ((m_Widget == null) ? "null" : m_Widget.GetType().ToString());
		if (val == null)
		{
			throw new InvalidOperationException("Can't cast " + text + " to " + typeof(T));
		}
		return val;
	}

	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public virtual void OnDeselection()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnAction()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnIncrement(bool fast)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnDecrement(bool fast)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual DebugUIHandlerWidget Previous()
	{
		if (previousUIHandler != null)
		{
			return previousUIHandler;
		}
		if (parentUIHandler != null)
		{
			return parentUIHandler;
		}
		return null;
	}

	public virtual DebugUIHandlerWidget Next()
	{
		if (nextUIHandler != null)
		{
			return nextUIHandler;
		}
		if (parentUIHandler != null)
		{
			DebugUIHandlerWidget debugUIHandlerWidget = parentUIHandler;
			while (debugUIHandlerWidget != null)
			{
				DebugUIHandlerWidget debugUIHandlerWidget2 = debugUIHandlerWidget.nextUIHandler;
				if (debugUIHandlerWidget2 != null)
				{
					return debugUIHandlerWidget2;
				}
				debugUIHandlerWidget = debugUIHandlerWidget.parentUIHandler;
			}
		}
		return null;
	}
}
