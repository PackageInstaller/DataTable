using System;
using System.Collections.Generic;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGCommandData
{
	public string commandId;

	public string sourceMacro;

	public string waitType;

	public Dictionary<string, string> parameters = new Dictionary<string, string>();

	public Dictionary<string, string> resolvedResources = new Dictionary<string, string>();

	public string Get(string key, string defaultValue = "")
	{
		if (parameters == null || !parameters.TryGetValue(key, out var value))
		{
			return defaultValue;
		}
		return value ?? defaultValue;
	}

	public string GetResolved(string key, string defaultValue = "")
	{
		if (resolvedResources == null || !resolvedResources.TryGetValue(key, out var value))
		{
			return defaultValue;
		}
		return value ?? defaultValue;
	}
}
