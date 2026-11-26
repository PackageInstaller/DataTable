using System;

namespace AzurEngine.Streamix.Render;

public readonly struct DrawGroupKey(int archetypeId, int lodLevel, int rendererIndex, long defaultMask, long keywordMask, EShaderPassType passType, int shaderOverrideId = 0) : IEquatable<DrawGroupKey>
{
	public readonly int ArchetypeId = archetypeId;

	public readonly int LodLevel = lodLevel;

	public readonly int RendererIndex = rendererIndex;

	public readonly long DefaultMask = defaultMask;

	public readonly long KeywordMask = keywordMask;

	public readonly EShaderPassType PassType = passType;

	public readonly int ShaderOverrideId = shaderOverrideId;

	public bool Equals(DrawGroupKey other)
	{
		if (ArchetypeId == other.ArchetypeId && LodLevel == other.LodLevel && RendererIndex == other.RendererIndex && DefaultMask == other.DefaultMask && KeywordMask == other.KeywordMask && PassType == other.PassType)
		{
			return ShaderOverrideId == other.ShaderOverrideId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is DrawGroupKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(ArchetypeId, LodLevel, RendererIndex, DefaultMask, KeywordMask, PassType, ShaderOverrideId);
	}
}
