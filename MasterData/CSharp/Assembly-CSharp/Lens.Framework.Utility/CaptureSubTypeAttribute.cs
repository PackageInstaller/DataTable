using System;

namespace Lens.Framework.Utility;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public sealed class CaptureSubTypeAttribute : Attribute
{
	public Type[] SubTypes { get; }

	public CaptureSubTypeAttribute(Type subType)
	{
		SubTypes = new Type[1] { subType };
	}

	public CaptureSubTypeAttribute(params Type[] subTypes)
	{
		SubTypes = subTypes;
	}
}
