using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class MemberMetaInfoAttribute : TypeMetaInfoAttribute
{
	private bool m_bIsReadonly;

	private float m_range = 1f;

	public bool IsReadonly => m_bIsReadonly;

	public float Range => m_range;

	public MemberMetaInfoAttribute(string displayName, string description, bool bReadOnly)
		: this(displayName, description)
	{
		m_bIsReadonly = bReadOnly;
	}

	public MemberMetaInfoAttribute(string displayName, string description)
		: this(displayName, description, 1f)
	{
	}

	public MemberMetaInfoAttribute(string displayName, string description, float range)
		: base(displayName, description)
	{
		m_range = range;
	}

	public MemberMetaInfoAttribute()
	{
	}

	public MemberMetaInfoAttribute(bool bReadonly)
		: this()
	{
		m_bIsReadonly = bReadonly;
	}

	private static string getEnumName(object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		Type type = obj.GetType();
		if (!type.IsEnum)
		{
			return string.Empty;
		}
		string name = Enum.GetName(type, obj);
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		return name;
	}

	public static string GetEnumDisplayName(object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		string result = getEnumName(obj);
		Attribute[] array = (Attribute[])obj.GetType().GetField(obj.ToString()).GetCustomAttributes(typeof(MemberMetaInfoAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = ((MemberMetaInfoAttribute)array[0]).DisplayName;
		}
		return result;
	}

	public static string GetEnumDescription(object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		string result = getEnumName(obj);
		Attribute[] array = (Attribute[])obj.GetType().GetField(obj.ToString()).GetCustomAttributes(typeof(MemberMetaInfoAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = ((MemberMetaInfoAttribute)array[0]).Description;
		}
		return result;
	}
}
