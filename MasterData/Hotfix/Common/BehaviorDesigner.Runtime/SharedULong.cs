using System;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedULong : SharedVariable<ulong>
{
	public static implicit operator SharedULong(uint value)
	{
		return new SharedULong
		{
			mValue = value
		};
	}
}
