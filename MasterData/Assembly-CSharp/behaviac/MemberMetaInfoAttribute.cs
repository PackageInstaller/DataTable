using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class MemberMetaInfoAttribute : TypeMetaInfoAttribute
{
	private bool _0024Eb;

	private float _0024fb = 1f;

	public bool IsReadonly => _0024Eb;

	public float Range => _0024fb;

	public MemberMetaInfoAttribute(string _1, string _1, bool _1)
		: this(_1, _1)
	{
		_0024Eb = _1;
	}

	public MemberMetaInfoAttribute(string _1, string _1)
		: this(_1, _1, 1f)
	{
	}

	public MemberMetaInfoAttribute(string _1, string _1, float _1)
		: base(_1, _1)
	{
		_0024fb = _1;
	}

	public MemberMetaInfoAttribute()
	{
	}

	public MemberMetaInfoAttribute(bool _1)
		: this()
	{
		_0024Eb = _1;
	}

	private static string _0024Rb(object _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		Type type = _1.GetType();
		if (!type.IsEnum)
		{
			return string.Empty;
		}
		string name = Enum.GetName(type, _1);
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		return name;
	}

	public static string _0024sb(object _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		string result = _0024Rb(_1);
		Attribute[] array = (Attribute[])_1.GetType().GetField(_1.ToString()).GetCustomAttributes(typeof(MemberMetaInfoAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = ((MemberMetaInfoAttribute)array[0]).DisplayName;
		}
		return result;
	}

	public static string _0024Sb(object _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		string result = _0024Rb(_1);
		Attribute[] array = (Attribute[])_1.GetType().GetField(_1.ToString()).GetCustomAttributes(typeof(MemberMetaInfoAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = ((MemberMetaInfoAttribute)array[0]).Description;
		}
		return result;
	}
}
