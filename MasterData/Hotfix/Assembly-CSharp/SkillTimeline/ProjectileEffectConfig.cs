using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public struct ProjectileEffectConfig
{
	public OHEOPOLHPCO SkillEffectRouteType;

	public DynamicSkillEffectRoute Route;

	public GradeEffectConfig[] GradeEffect;

	public CostumePartEffectConfig[] CostumePartEffect;

	public DDCPHGEJJEK PathMode;

	public string EffectPath;

	public string[] RandomEffectPaths;

	[Tooltip("开启后会自动加载特效路径中以_Low结尾的特效资源，适用于低配模式")]
	public bool AutoLowRes;

	public AnimationCurve Curve;

	public bool PlayOnSurface;

	public float Velocity;

	public int EndDelay;

	public BELDGDABHBD CurveDirectionType;

	public bool CurveIsLoop;

	public float CurveLoopLength;

	public float CurveUnitLength;

	public int EndResidual;

	public int EndBackVelocity;

	public DKOLHOGMFEH EndBackDirection;

	public JECEHEFJDCF BirthTiming;

	public int RandomBirthTimeCount;

	public int FixBirthTimeCount;

	public int FixedIntervalBirthTimeCount;

	public EffectOffset Offset;

	public ScaleConfig ScaleConfig;

	public bool IsDamageDivide;

	public bool IsDamageTextScale;

	public float DamageTextScale;

	public bool IsUseTransformPosition;

	public ProjectileEffectExtraConfig[] ExtraRouteConfig;

	private bool IsRandomPath => PathMode == DDCPHGEJJEK.Random;

	private bool IsSinglePath => PathMode == DDCPHGEJJEK.Single;

	private bool _ShowCurve
	{
		get
		{
			if (SkillEffectRouteType != OHEOPOLHPCO.Parabola && SkillEffectRouteType != OHEOPOLHPCO.ThrowingStick)
			{
				return SkillEffectRouteType == OHEOPOLHPCO.Curve;
			}
			return true;
		}
	}

	private bool _ShowCurveArgs => SkillEffectRouteType == OHEOPOLHPCO.Curve;

	private bool _ShowCurveLoopLength
	{
		get
		{
			if (_ShowCurveArgs)
			{
				return CurveIsLoop;
			}
			return false;
		}
	}

	private bool _ShowCurveUnitLength
	{
		get
		{
			if (_ShowCurveArgs)
			{
				return !CurveIsLoop;
			}
			return false;
		}
	}

	private bool _ShowResidual
	{
		get
		{
			if (SkillEffectRouteType != OHEOPOLHPCO.Lightening)
			{
				return SkillEffectRouteType == OHEOPOLHPCO.LighteningChain;
			}
			return true;
		}
	}

	private bool _RandomBirthTiming => BirthTiming == JECEHEFJDCF.RandomTime;

	private bool _FixBirthTiming => BirthTiming == JECEHEFJDCF.FixTime;

	private bool _FixedIntervalBirthTiming => BirthTiming == JECEHEFJDCF.FixedInterval;

	public bool AllowSetScaleZ
	{
		get
		{
			if (SkillEffectRouteType != OHEOPOLHPCO.Laser && SkillEffectRouteType != OHEOPOLHPCO.Lightening)
			{
				return SkillEffectRouteType != OHEOPOLHPCO.LighteningChain;
			}
			return false;
		}
	}

	private bool ShowExtra => SkillEffectRouteType == OHEOPOLHPCO.ThrowingStick;

	public ProjectileEffectExtraConfig FirstExtraRouteConfig
	{
		get
		{
			if (ExtraRouteConfig == null || ExtraRouteConfig.Length == 0)
			{
				return null;
			}
			return ExtraRouteConfig[0];
		}
	}

	private void DEGOAPABKIG()
	{
		HNBMFLCDKGA();
	}

	private void HNBMFLCDKGA()
	{
		if (ScaleConfig.Enable && !AllowSetScaleZ && Math.Abs(ScaleConfig.Scale.z - 1f) > float.Epsilon)
		{
			Debug.LogWarning("已重置配置的缩放值的z值为1。因为路径类型选择了激光Laser、闪电链Lightening中的一种。");
			ScaleConfig.Scale.z = 1f;
		}
	}

	private void IONFBEKHIGH()
	{
		ProjectileEffectExtraConfig[] extraRouteConfig = ExtraRouteConfig;
		foreach (ProjectileEffectExtraConfig projectileEffectExtraConfig in extraRouteConfig)
		{
			if (ExtraRouteConfig != null)
			{
				projectileEffectExtraConfig.ShowCurve = SkillEffectRouteType == OHEOPOLHPCO.Parabola || SkillEffectRouteType == OHEOPOLHPCO.ThrowingStick;
			}
		}
		HNBMFLCDKGA();
	}
}
