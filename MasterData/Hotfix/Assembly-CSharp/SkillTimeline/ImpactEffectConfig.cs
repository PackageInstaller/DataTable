using System;
using System.Collections.Generic;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public struct ImpactEffectConfig
{
	public LCJMLMCGDLK PointType;

	public GradeEffectConfig[] GradeEffect;

	public CostumePartEffectConfig[] CostumePartEffect;

	public DDCPHGEJJEK PathMode;

	public string RecipientEffectPath;

	public string[] RandomEffectPaths;

	public List<int> ReplaceGroupId;

	public OIBGDOCOIBC StartType;

	public uint StartMultiPartBodyId;

	public uint StartBattleItemId;

	public PIMILFHPNJI StartLogicPoint;

	public int Duration;

	public int StartDelay;

	public bool IsBaseWorld;

	public Vector3 StartOffset;

	public Vector3 StartRandom;

	public ScaleConfig ScaleConfig;

	public ProjectileSkillBirthBindType BirthBindType;

	public IJMHLMPLFGA RotationType;

	public bool IsPlayHurtAction;

	public bool IsPlaySameTime;

	[SerializeField]
	private HurtInfo m_HurtInfo;

	private bool IsRandomPath => PathMode == DDCPHGEJJEK.Random;

	private bool IsSinglePath => PathMode == DDCPHGEJJEK.Single;

	private bool _ScaleConfig => StartType != OIBGDOCOIBC.CameraEffectRoot;

	public HurtInfo HurtInfo => m_HurtInfo;

	private void KDEBIBJLHFJ()
	{
		if (StartType == OIBGDOCOIBC.CameraEffectRoot)
		{
			ScaleConfig.Enable = false;
		}
	}
}
