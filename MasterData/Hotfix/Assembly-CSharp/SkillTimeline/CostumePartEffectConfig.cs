using System;

namespace SkillTimeline;

[Serializable]
public struct CostumePartEffectConfig
{
	public uint CostumePartId;

	public DDCPHGEJJEK PathMode;

	public string Path;

	public string[] RandomEffectPaths;

	public ScaleConfig ScaleConfig;

	private bool IsRandomPath => PathMode == DDCPHGEJJEK.Random;

	private bool IsSinglePath => PathMode == DDCPHGEJJEK.Single;
}
