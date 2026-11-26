using System;

namespace UnityEngine.Rendering.Azur;

public class AssetReferenceAttribute : Attribute
{
	public string path;

	public AssetReferenceAttribute(string path)
	{
		this.path = path;
	}
}
