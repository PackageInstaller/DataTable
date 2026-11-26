using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ToggleableValue<T>
{
	public bool toggled;

	public T value;

	public string labelName = "Label";

	public string paramName;

	public ToggleableValue(bool toggled, T defaultValue, string labelName, string paramName)
	{
		value = defaultValue;
		this.labelName = labelName;
		this.paramName = paramName;
	}

	public ToggleableValue(ToggleableValue<T> original)
	{
		toggled = original.toggled;
		value = original.value;
		labelName = original.labelName;
		paramName = original.paramName;
	}
}
