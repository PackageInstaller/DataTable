using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class LockOnExecuteAttribute : Attribute
{
	public ELockOnExecuteType LockOnExecuteType;

	public LockOnExecuteAttribute(ELockOnExecuteType type)
	{
		LockOnExecuteType = type;
	}
}
