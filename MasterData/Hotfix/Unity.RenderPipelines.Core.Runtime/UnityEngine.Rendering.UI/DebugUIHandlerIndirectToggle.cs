using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerIndirectToggle : DebugUIHandlerWidget
{
	public Text nameLabel;

	public Toggle valueToggle;

	public Image checkmarkImage;

	public Func<int, bool> getter;

	public Action<int, bool> setter;

	internal int index;

	public void Init()
	{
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
		bool arg = !getter(index);
		setter(index, arg);
		UpdateValueLabel();
	}

	internal void UpdateValueLabel()
	{
		if (valueToggle != null)
		{
			valueToggle.isOn = getter(index);
		}
	}

	public DebugUIHandlerIndirectToggle()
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
