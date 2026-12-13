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

	public ParamMetaInfoAttribute(string _1, string _1, string _1)
		: base(_1, _1)
	{
		_0024Fb = _1;
		_0024gb = float.MinValue;
		_0024Gb = float.MaxValue;
	}

	public ParamMetaInfoAttribute(string _1, string _1, string _1, float _1, float _1)
		: base(_1, _1)
	{
		_0024Fb = _1;
		_0024gb = _1;
		_0024Gb = _1;
	}
}
