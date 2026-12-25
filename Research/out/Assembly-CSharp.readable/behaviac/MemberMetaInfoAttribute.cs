using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class MemberMetaInfoAttribute : TypeMetaInfoAttribute
{
	private bool _0024Eb;

	private float _0024fb = 1f;

	public bool IsReadonly => _0024Eb;

	public float Range => _0024fb;

	public MemberMetaInfoAttribute(string p1, string p2, bool p3)
		: this(p1, p2)
	{
		_0024Eb = p3;
	}

	public MemberMetaInfoAttribute(string p1, string p2)
		: this(p1, p2, 1f)
	{
	}

	public MemberMetaInfoAttribute(string p1, string p2, float p3)
		: base(p1, p2)
	{
		_0024fb = p3;
	}

	public MemberMetaInfoAttribute()
	{
	}

	public MemberMetaInfoAttribute(bool p1)
		: this()
	{
		_0024Eb = p1;
	}

	private static string _0024Rb(object p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		Type type = p1.GetType();
		if (!type.IsEnum)
		{
			return string.Empty;
		}
		string name = Enum.GetName(type, p1);
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		return name;
	}

	public static string _0024sb(object p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		string result = _0024Rb(p1);
		Attribute[] array = (Attribute[])p1.GetType().GetField(p1.ToString()).GetCustomAttributes(typeof(MemberMetaInfoAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = ((MemberMetaInfoAttribute)array[0]).DisplayName;
		}
		return result;
	}

	public static string _0024Sb(object p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		string result = _0024Rb(p1);
		Attribute[] array = (Attribute[])p1.GetType().GetField(p1.ToString()).GetCustomAttributes(typeof(MemberMetaInfoAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = ((MemberMetaInfoAttribute)array[0]).Description;
		}
		return result;
	}
}
