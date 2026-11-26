using System;

namespace UnityEngine.Rendering.Azur;

public class GUIDReferenceAttribute : PropertyAttribute
{
	public string path { get; private set; }

	public Type type { get; private set; }

	public GUIDReferenceAttribute(string path, Type type)
	{
		this.path = path;
		this.type = type;
	}
}
