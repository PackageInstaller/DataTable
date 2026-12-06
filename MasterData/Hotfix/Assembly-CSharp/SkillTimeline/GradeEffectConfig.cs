using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public struct GradeEffectConfig
{
	[PMDFLGNELHJ(0f, 6f)]
	public Vector2Int GradeRange;

	public DDCPHGEJJEK PathMode;

	public string Path;

	public string[] RandomEffectPaths;

	public ScaleConfig ScaleConfig;

	private bool IsRandomPath => PathMode == DDCPHGEJJEK.Random;

	private bool IsSinglePath => PathMode == DDCPHGEJJEK.Single;
}
