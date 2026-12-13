using System;
using System.Reflection;

namespace behaviac;

public class CProperyInfo : CMemberBase
{
	private PropertyInfo _0024Re;

	public override Type MemberType => _0024Re.PropertyType;

	private static MethodInfo _0024aC(PropertyInfo _1)
	{
		return _1.GetGetMethod();
	}

	private static MethodInfo _0024AC(PropertyInfo _1)
	{
		return _1.GetSetMethod();
	}

	public CProperyInfo(PropertyInfo _1, MemberMetaInfoAttribute _1)
		: base(_1.Name, _1)
	{
		_0024Re = _1;
	}

	public override string _0024muc()
	{
		return _0024Re.DeclaringType.FullName;
	}

	public override object _0024ouc(object _1)
	{
		if (_0024Luc())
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
				return methodInfo2.Invoke(_1, null);
			}
		}
		return null;
	}

	public override void _0024Ouc(object _1, object _1)
	{
		MethodInfo methodInfo = _0024AC(_0024Re);
		if (!(methodInfo == null))
		{
			methodInfo.Invoke(_1, new object[1] { _1 });
		}
	}
}
