using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class PreallocateBaseReliableMsgAttribute : Attribute
{
	public int InitialCount { get; }

	public PreallocateBaseReliableMsgAttribute(int initialCount = 10)
	{
		InitialCount = initialCount;
	}
}
