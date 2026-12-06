using System;
using System.Reflection;

namespace behaviac;

public class CFieldInfo : CMemberBase
{
	protected FieldInfo field_;

	public override Type MemberType => field_.FieldType;

	public CFieldInfo(FieldInfo f, MemberMetaInfoAttribute a)
		: base(f.Name, a)
	{
		field_ = f;
	}

	public override bool ISSTATIC()
	{
		return field_.IsStatic;
	}

	public override string GetClassNameString()
	{
		return field_.DeclaringType.FullName;
	}

	public override object Get(object agentFrom)
	{
		if (ISSTATIC())
		{
			return field_.GetValue(null);
		}
		return field_.GetValue(agentFrom);
	}

	public override void Set(object objectFrom, object v)
	{
		field_.SetValue(objectFrom, v);
	}
}
