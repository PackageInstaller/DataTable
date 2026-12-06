using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public class ParamMetaInfoAttribute : TypeMetaInfoAttribute
{
	private string defaultValue_;

	private float rangeMin_ = float.MinValue;

	private float rangeMax_ = float.MaxValue;

	public string DefaultValue => defaultValue_;

	public float RangeMin => rangeMin_;

	public float RangeMax => rangeMax_;

	public ParamMetaInfoAttribute()
	{
	}

	public ParamMetaInfoAttribute(string displayName, string description, string defaultValue)
		: base(displayName, description)
	{
		defaultValue_ = defaultValue;
		rangeMin_ = float.MinValue;
		rangeMax_ = float.MaxValue;
	}

	public ParamMetaInfoAttribute(string displayName, string description, string defaultValue, float rangeMin, float rangeMax)
		: base(displayName, description)
	{
		defaultValue_ = defaultValue;
		rangeMin_ = rangeMin;
		rangeMax_ = rangeMax;
	}
}
