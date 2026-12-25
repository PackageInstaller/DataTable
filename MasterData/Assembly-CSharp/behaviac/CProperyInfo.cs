using System;
using System.Reflection;

namespace behaviac;

public class CProperyInfo : CMemberBase
{
	private PropertyInfo _0024Re;

	public override Type MemberType => _0024Re.PropertyType;

	private static MethodInfo _0024aC(PropertyInfo p1)
	{
		return p1.GetGetMethod();
	}

	private static MethodInfo _0024AC(PropertyInfo p1)
	{
		return p1.GetSetMethod();
	}

	public CProperyInfo(PropertyInfo p1, MemberMetaInfoAttribute p2)
		: base(p1.Name, p2)
	{
		_0024Re = p1;
	}

	public override string _0024dZc()
	{
		return _0024Re.DeclaringType.FullName;
	}

	public override object _0024fZc(object p1)
	{
		if (_0024CZc())
		{
			MethodInfo methodInfo = _0024aC(_0024Re);
			if (methodInfo != null)
			{
				return methodInfo.Invoke(null, null);
			}
		}
		else
		{
			MethodInfo methodInfo2 = _0024aC(_0024Re);
			if (methodInfo2 != null)
			{
				return methodInfo2.Invoke(p1, null);
			}
		}
		return null;
	}

	public override void _0024FZc(object p1, object p2)
	{
		MethodInfo methodInfo = _0024AC(_0024Re);
		if (!(methodInfo == null))
		{
			methodInfo.Invoke(p1, new object[1] { p2 });
		}
	}
}
