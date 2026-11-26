using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Label("位移")]
public class TDisplacementElementParams : TElementParams
{
	public enum EDisplacementType
	{
		[Description("直线")]
		Line,
		[Description("目标")]
		Target,
		[Description("基于元素执行者K周围单位位置")]
		KeyFrame
	}

	public enum ELineMoveType
	{
		[Description("匀速运动")]
		UniformMotion,
		[Description("曲线非匀速运动")]
		CurveMotion
	}

	public enum EPositionType
	{
		[Description("自身")]
		Self,
		[Description("技能目标原点")]
		SkillLockTarget,
		[Description("技能目标缓存点")]
		SkillTargetPosition,
		[Description("技能目标被击点")]
		SkillLockTargetBeHitPoint
	}

	public enum ERayCastType
	{
		[Description("圆形检测")]
		Sphere,
		[Description("矩形检测")]
		Box
	}

	public EDisplacementType displacementType;

	public int durationTime;

	public EPositionType positionType;

	public ERayCastType rayCastType;

	public ELineMoveType moveType;

	public float speed;

	public MyCurve displacementCurve;

	public bool isFollowTarget;

	public ETargetType targetType;

	[NonSerialized]
	public EEntityTypeFilter entityType;

	public long entityFilterData;

	public Vector3 offsetPos;

	public int interruptPriority;

	public float radius;

	public Vector3 size;

	public Vector3 euler;

	public bool useBindPoint;

	[FormerlySerializedAs("bindPointName")]
	public string bindPoint;

	public List<DisplacementElementKeyFrameData> KeyFrameDatas;

	public bool followDirection;

	public float maxDistance;

	public override EElementType EElementType => EElementType.DisplacementElement;

	public override Type RuntimeType => typeof(DisplacementElement);
}
