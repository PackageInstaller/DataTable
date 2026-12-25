using System;
using System.Reflection;

namespace behaviac;

public class CFieldInfo : CMemberBase
{
	protected FieldInfo field_;

	public override Type MemberType => field_.FieldType;

	public CFieldInfo(FieldInfo p1, MemberMetaInfoAttribute p2)
		: base(p1.Name, p2)
	{
		field_ = p1;
	}

	public override bool _0024CZc()
	{
		return field_.IsStatic;
	}

	public override string _0024dZc()
	{
		return field_.DeclaringType.FullName;
	}

	public override object _0024fZc(object p1)
	{
		if (_0024CZc())
		{
			return field_.GetValue(null);
		}
		return field_.GetValue(p1);
	}

	public override void _0024FZc(object p1, object p2)
	{
		field_.SetValue(p1, p2);
	}
}
