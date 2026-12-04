using System;

namespace CSnap.Client;

[AttributeUsage(AttributeTargets.Class)]
public class LobbyGuideNodeAttribute : Attribute
{
	public Type MappedType { get; private set; }

	public LobbyGuideNodeAttribute(Type mappedType)
	{
		MappedType = mappedType;
	}
}
