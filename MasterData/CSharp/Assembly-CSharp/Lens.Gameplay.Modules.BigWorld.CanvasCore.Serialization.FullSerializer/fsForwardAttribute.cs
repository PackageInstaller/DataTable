using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
public sealed class fsForwardAttribute : Attribute
{
	public string MemberName;

	public fsForwardAttribute(string memberName)
	{
		MemberName = memberName;
	}
}
