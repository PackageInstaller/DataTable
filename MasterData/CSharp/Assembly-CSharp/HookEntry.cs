using System;

[Serializable]
public class HookEntry
{
	public string displayName;

	public string typeName;

	public string memberName;

	public HookType hookType;

	public string prefixTypeName;

	[NonSerialized]
	public bool enabled;

	[NonSerialized]
	public bool lastEnabled;
}
