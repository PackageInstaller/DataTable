using System;
using System.Reflection;

namespace behaviac;

public class CProperyInfo : CMemberBase
{
	private PropertyInfo property_;

	public override Type MemberType => property_.PropertyType;

	private static MethodInfo getGetMethod(PropertyInfo property)
	{
		return property.GetGetMethod();
	}

	private static MethodInfo getSetMethod(PropertyInfo property)
	{
		return property.GetSetMethod();
	}

	public CProperyInfo(PropertyInfo p, MemberMetaInfoAttribute a)
		: base(p.Name, a)
	{
		property_ = p;
	}

	public override string GetClassNameString()
	{
		return property_.DeclaringType.FullName;
	}

	public override object Get(object agentFrom)
	{
		if (ISSTATIC())
		{
			MethodInfo getMethod = getGetMethod(property_);
			if (getMethod != null)
			{
				return getMethod.Invoke(null, null);
			}
		}
		else
		{
			MethodInfo getMethod2 = getGetMethod(property_);
			if (getMethod2 != null)
			{
				return getMethod2.Invoke(agentFrom, null);
			}
		}
		return null;
	}

	public override void Set(object objectFrom, object v)
	{
		MethodInfo setMethod = getSetMethod(property_);
		if (!(setMethod == null))
		{
			setMethod.Invoke(objectFrom, new object[1] { v });
		}
	}
}
