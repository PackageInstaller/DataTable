using UnityEngine.UI;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerToggle : DebugUIHandlerWidget
{
	public Text nameLabel;

	public Toggle valueToggle;

	public Image checkmarkImage;

	protected internal DebugUI.BoolField m_Field;

	internal override void SetWidget(DebugUI.Widget widget)
	{
		base.SetWidget(widget);
		m_Field = CastWidget<DebugUI.BoolField>();
		nameLabel.text = m_Field.displayName;
		UpdateValueLabel();
	}

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
	{
		nameLabel.color = colorSelected;
		checkmarkImage.color = colorSelected;
		return true;
	}

	public override void OnDeselection()
	{
		nameLabel.color = colorDefault;
		checkmarkImage.color = colorDefault;
	}

	public override void OnAction()
	{
		bool value = !m_Field.GetValue();
		m_Field.SetValue(value);
		UpdateValueLabel();
	}

	protected virtual void UpdateValueLabel()
	{
		if (valueToggle != null)
		{
			valueToggle.isOn = m_Field.GetValue();
		}
	}

	public DebugUIHandlerToggle()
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
