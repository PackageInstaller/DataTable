using UnityEngine.UI;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerFloatField : DebugUIHandlerWidget
{
	public Text nameLabel;

	public Text valueLabel;

	private DebugUI.FloatField m_Field;

	internal override void SetWidget(DebugUI.Widget widget)
	{
		base.SetWidget(widget);
		m_Field = CastWidget<DebugUI.FloatField>();
		nameLabel.text = m_Field.displayName;
		UpdateValueLabel();
	}

	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
	{
		nameLabel.color = colorSelected;
		valueLabel.color = colorSelected;
		return true;
	}

	public override void OnDeselection()
	{
		nameLabel.color = colorDefault;
		valueLabel.color = colorDefault;
	}

	public override void OnIncrement(bool fast)
	{
		ChangeValue(fast, 1f);
	}

	public override void OnDecrement(bool fast)
	{
		ChangeValue(fast, -1f);
	}

	private void ChangeValue(bool fast, float multiplier)
	{
		float value = m_Field.GetValue();
		value += m_Field.incStep * (fast ? m_Field.incStepMult : 1f) * multiplier;
		m_Field.SetValue(value);
		UpdateValueLabel();
	}

	private void UpdateValueLabel()
	{
		valueLabel.text = m_Field.GetValue().ToString("N" + m_Field.decimals);
	}

	public DebugUIHandlerFloatField()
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
