using System;
using System.Reflection;

namespace behaviac;

public class CFieldInfo : CMemberBase
{
	protected FieldInfo field_;

	public override Type MemberType => field_.FieldType;

	public CFieldInfo(FieldInfo _1, MemberMetaInfoAttribute _1)
		: base(_1.Name, _1)
	{
		field_ = _1;
	}

	public override bool _0024Luc()
	{
		return field_.IsStatic;
	}

	public override string _0024muc()
	{
		return field_.DeclaringType.FullName;
	}

	public override object _0024ouc(object _1)
	{
		if (_0024Luc())
		{
			return field_.GetValue(null);
		}
		return field_.GetValue(_1);
	}

	public override void _0024Ouc(object _1, object _1)
	{
		field_.SetValue(_1, _1);
	}
}
