using System;
using GF2.Battle.Meta;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class SharedLong : SharedVariable<Unique>
{
	public static implicit operator SharedLong(Unique value)
	{
		return new SharedLong
		{
			mValue = value
		};
	}
}
