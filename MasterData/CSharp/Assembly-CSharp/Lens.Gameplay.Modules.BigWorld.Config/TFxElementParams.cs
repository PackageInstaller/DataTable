using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("FX")]
public class TFxElementParams : TElementParams
{
	[Label("特效类型")]
	public EFxElementType fxElementType;

	[Label("震屏类型")]
	public CameraShakeType shakeType;

	[Label("非玩家生\ufffd?")]
	public bool flag;

	[HideInInspector]
	public MyFloat floatParam1 = 1;

	[HideInInspector]
	public MyFloat floatParam2 = 1;

	[HideInInspector]
	public MyFloat floatParam3 = 1;

	[HideInInspector]
	public MyFloat floatParam4 = 1;

	[HideInInspector]
	public int intParam1;

	[HideInInspector]
	public int intParam2;

	[HideInInspector]
	public int intParam3;

	[HideInInspector]
	public int intParam4;

	[HideInInspector]
	public int currentFrame;

	[HideInInspector]
	public MyVector3 myVector3Param1 = MyVector3.zero;

	[HideInInspector]
	public Vector4 vertor4Param1;

	[HideInInspector]
	public MyVector3 posFreParam;

	[HideInInspector]
	public MyVector3 posAmpParam;

	[HideInInspector]
	public MyVector3 rotFreParam;

	[HideInInspector]
	public MyVector3 rotAmpParam;

	[HideInInspector]
	public bool isRandom;

	[HideInInspector]
	public MyFloat m_dampingTime;

	[HideInInspector]
	public List<MyVector3> rotationList = new List<MyVector3>(1);

	[HideInInspector]
	public List<MyVector3> offsetList = new List<MyVector3>(1);

	[HideInInspector]
	public List<MyVector3> frameDataInfoList = new List<MyVector3>(1);

	[HideInInspector]
	public MyCurve curveParam1 = new MyCurve();

	[Label("预设受击效果")]
	[HideInInspector]
	public int knockBackId;

	[Label("冲击力")]
	[HideInInspector]
	public int knockBackForce;

	[Label("是否修改受击曲线")]
	[HideInInspector]
	public bool isModifyKnockBackConfig;

	[Label("被击单位朝向")]
	[HideInInspector]
	public TDamageElementParams.EEntityRotateType entityRotateType;

	[Label("受击位移方向")]
	[HideInInspector]
	public TDamageElementParams.EDamageRotateType rotateType;

	[Label("位移方向旋转角度")]
	[HideInInspector]
	public float displacementRotation;

	[Label("地面曲线修正系数(时间|高度|距离)")]
	[HideInInspector]
	public Vector3 groundCurveRatio = Vector3.one;

	[Label("空中曲线修正系数(时间|高度|距离)")]
	[HideInInspector]
	public Vector3 airCurveRatio = Vector3.one;

	[Label("是否限制击飞高度")]
	[HideInInspector]
	public bool isLimitHeight;

	[Label("击飞高度限制值")]
	[HideInInspector]
	public float limitHeight = 1.22f;

	[Label("高度限制时的下落速度")]
	[HideInInspector]
	public float limitFallSpeed = 0.1f;

	[HideInInspector]
	public bool disableBoneShake;

	[Label("抖动幅度")]
	[HideInInspector]
	public MyFloat amp;

	[Label("位移曲线")]
	public AnimationCurve forwardCurve;

	[Label("高度位移曲线")]
	public AnimationCurve heightCurve;

	public override EElementType EElementType => EElementType.FxElement;

	public override Type RuntimeType => typeof(FxElement);
}
