using System;

namespace AzurEngine.Streamix.Archetype;

[Serializable]
public readonly struct ShaderOverridePair(string sourceShaderName, string targetShaderName) : IEquatable<ShaderOverridePair>
{
	public readonly string SourceShaderName = sourceShaderName;

	public readonly string TargetShaderName = targetShaderName;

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

	public bool Equals(ShaderOverridePair other)
	{
		if (string.Equals(SourceShaderName, other.SourceShaderName, StringComparison.Ordinal))
		{
			return string.Equals(TargetShaderName, other.TargetShaderName, StringComparison.Ordinal);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is ShaderOverridePair other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(SourceShaderName, TargetShaderName);
	}

	public override string ToString()
	{
		return SourceShaderName + " -> " + TargetShaderName;
	}
}
