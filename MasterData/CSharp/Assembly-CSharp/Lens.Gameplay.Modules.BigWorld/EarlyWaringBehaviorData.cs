using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class EarlyWaringBehaviorData
{
	public SkillEarlyWaringBehaviorData.EarlyWaringType _curEarlyWaringType;

	public string _effectPath;

	public string _mediaPackName;

	public string audioPackName;

	public SkillEarlyWaringBehaviorData.CircleScaleType _circleScaleType;

	public float _circleAngle;

	public float _circleRadius;

	public float _circleInnerRadius;

	public SkillEarlyWaringBehaviorData.RectangeScaleType _rectangeScaleType;

	public float _rectangeHeight;

	public float _rectangeWidth;

	public string _bindPointName;

	public bool lockTarget;

	public string _bindPointName2;

	public float maxDistance;

	public int _flashFrame;

	public bool passObstacle = true;

	public bool passEnemy = true;

	public EEffectBindType _effectBindType;

	public EEffectScaleType _effectScaleType;

	public MyVector3 _effectScale;

	public int _effectDuration;

	public SkillEarlyWaringBehaviorData.TargetType _positionTargetType;

	public SkillEarlyWaringBehaviorData.TargetType _rotationTargetType;

	public MyVector3 _offsetVector;

	public MyVector3 _eulerVector;

	public float _rotationAngle;

	public float _cutSceneTime;

	public float fadeDuration;

	public int duration;

	public Vector3 lineDirection = Vector3.forward;

	public bool fllowBindPointRot;

	public bool ignoreRotate;

	public MyCurve scanCurve = MyCurve.Generate(AnimationCurve.Linear(0f, 1f, 1f, 1f));

	public MyCurve _ScaleCurve = MyCurve.Generate(AnimationCurve.Linear(0f, 1f, 1f, 1f));
}
