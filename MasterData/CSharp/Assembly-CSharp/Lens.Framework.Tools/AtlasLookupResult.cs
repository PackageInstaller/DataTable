namespace Lens.Framework.Tools;

public struct AtlasLookupResult(string atlasName, bool isValid)
{
	public string atlasName = atlasName;

	public bool isValid = isValid;
}
