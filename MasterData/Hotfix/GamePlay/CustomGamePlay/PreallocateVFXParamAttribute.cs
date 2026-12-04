using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class PreallocateVFXParamAttribute : Attribute
{
	public int InitialCount { get; }

	public PreallocateVFXParamAttribute(int initialCount = 10)
	{
		InitialCount = initialCount;
	}
}
