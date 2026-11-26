using System;

namespace UnityEngine.Rendering.Azur;

public class DefaultReferenceAttribute : PropertyAttribute
{
	public string path { get; private set; }

	public Type type { get; private set; }

	public DefaultReferenceAttribute(string path, Type type)
	{
		this.path = path;
		this.type = type;
	}
}
