using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public struct FixedEffectConfig
{
	public GradeEffectConfig[] GradeEffect;

	public CostumePartEffectConfig[] CostumePartEffect;

	public DDCPHGEJJEK PathMode;

	public string EffectPath;

	public string[] RandomEffectPaths;

	[Tooltip("开启后会自动加载特效路径中以_Low结尾的特效资源，适用于低配模式")]
	public bool AutoLowRes;

	public OIBGDOCOIBC StartType;

	public uint StartMultiPartBodyId;

	public uint StartBattleItemId;

	public PIMILFHPNJI StartLogicPoint;

	public FixedSkillBirthBindType BirthBindType;

	public GKHCOJPIBEF BirthRotationType;

	public OIBGDOCOIBC CasterType;

	public uint CasterMultiPartBodyId;

	public uint CasterBattleItemId;

	public PIMILFHPNJI CasterLogicPoint;

	public JECEHEFJDCF BirthTiming;

	public int RandomBirthTimeCount;

	public int FixBirthTimeCount;

	public int FixedIntervalBirthTimeCount;

	public bool IsBaseSelf;

	public Vector3 StartOffset;

	public Vector3 StartRandom;

	public ScaleConfig ScaleConfig;

	public bool IsDamageDivide;

	public ACECNGGEJDL PlayTiming;

	public bool IsDamageTextScale;

	public float DamageTextScale;

	public bool IsPlayHurtAction;

	[SerializeField]
	private HurtInfo m_HurtInfo;

	public bool IsManaged;

	public bool IgnorePause;

	private bool _ShowBirthRotationType
	{
		get
		{
			if (BirthBindType != FixedSkillBirthBindType.BindTransform)
			{
				return BirthBindType != FixedSkillBirthBindType.BindTransformWithScale;
			}
			return false;
		}
	}

	private bool _RandomBirthTiming => BirthTiming == JECEHEFJDCF.RandomTime;

	private bool _FixBirthTiming => BirthTiming == JECEHEFJDCF.FixTime;

	private bool _FixedIntervalBirthTiming => BirthTiming == JECEHEFJDCF.FixedInterval;

	private bool _ScaleConfig => StartType != OIBGDOCOIBC.CameraEffectRoot;

	public HurtInfo HurtInfo => m_HurtInfo;

	private bool IsRandomPath => PathMode == DDCPHGEJJEK.Random;

	private bool IsSinglePath => PathMode == DDCPHGEJJEK.Single;

	private void KDEBIBJLHFJ()
	{
		if (StartType == OIBGDOCOIBC.CameraEffectRoot)
		{
			ScaleConfig.Enable = false;
		}
	}
}
