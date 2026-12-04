using System;

[Serializable]
public struct MaterialPathMap(string name, string path)
{
	public string Name = name;

	public string Path = path;
}
