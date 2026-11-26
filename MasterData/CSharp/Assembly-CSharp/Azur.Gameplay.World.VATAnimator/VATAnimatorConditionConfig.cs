using System;

namespace Azur.Gameplay.World.VATAnimator;

[Serializable]
public class VATAnimatorConditionConfig
{
	public string parameterName;

	public VATAnimatorConditionMode mode = VATAnimatorConditionMode.Equals;

	public int intValue;

	public float floatValue;

	public bool boolValue;

	private bool UseIntValue
	{
		get
		{
			if (mode != VATAnimatorConditionMode.Equals)
			{
				return mode == VATAnimatorConditionMode.NotEqual;
			}
			return true;
		}
	}

	private bool UseFloatValue
	{
		get
		{
			if (mode != VATAnimatorConditionMode.Greater)
			{
				return mode == VATAnimatorConditionMode.Less;
			}
			return true;
		}
	}

	private bool UseBoolValue
	{
		get
		{
			if (mode != VATAnimatorConditionMode.If && mode != VATAnimatorConditionMode.IfNot)
			{
				return mode == VATAnimatorConditionMode.Trigger;
			}
			return true;
		}
	}
}
