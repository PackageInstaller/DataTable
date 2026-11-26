using System;
using AzurEngine.Streamix.Archetype;

namespace AzurEngine.Streamix.Debug;

[Serializable]
public class ShaderOverridePairEditable
{
	public string SourceShaderName;

	public string TargetShaderName;

	public bool IsValid
	{
		get
		{
			if (!string.IsNullOrEmpty(SourceShaderName))
			{
				return !string.IsNullOrEmpty(TargetShaderName);
			}
			return false;
		}
	}

	public ShaderOverridePair ToPair()
	{
		return new ShaderOverridePair(SourceShaderName, TargetShaderName);
	}
}
