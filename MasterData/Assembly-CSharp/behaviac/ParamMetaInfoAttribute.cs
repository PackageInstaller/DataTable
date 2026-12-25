using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public class ParamMetaInfoAttribute : TypeMetaInfoAttribute
{
	private string _0024Fb;

	private float _0024gb = float.MinValue;

	private float _0024Gb = float.MaxValue;

	public string DefaultValue => _0024Fb;

	public float RangeMin => _0024gb;

	public float RangeMax => _0024Gb;

	public ParamMetaInfoAttribute()
	{
	}

	public ParamMetaInfoAttribute(string p1, string p2, string p3)
		: base(p1, p2)
	{
		_0024Fb = p3;
		_0024gb = float.MinValue;
		_0024Gb = float.MaxValue;
	}

	public ParamMetaInfoAttribute(string p1, string p2, string p3, float p4, float p5)
		: base(p1, p2)
	{
		_0024Fb = p3;
		_0024gb = p4;
		_0024Gb = p5;
	}
}
