using System;

namespace Azur.Gameplay.World.VATAnimator;

[Serializable]
public class VATAnimatorParameterConfig
{
	public string name;

	public VATAnimatorParameterType type;

	public int defaultInt;

	public float defaultFloat;

	public bool defaultBool;

	private bool IsIntType => type == VATAnimatorParameterType.Int;

	private bool IsFloatType => type == VATAnimatorParameterType.Float;

	private bool IsBoolType
	{
		get
		{
			if (type != VATAnimatorParameterType.Bool)
			{
				return type == VATAnimatorParameterType.Trigger;
			}
			return true;
		}
	}
}
