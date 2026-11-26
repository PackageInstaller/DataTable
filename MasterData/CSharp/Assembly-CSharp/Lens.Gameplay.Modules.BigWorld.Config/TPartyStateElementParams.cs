using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("派对状态元素")]
public class TPartyStateElementParams : TElementParams
{
	[Label("状态类型")]
	public PartyStateType partyStateType;

	public List<TElementParams> injectElementDataList = new List<TElementParams>();

	[Label("持续时间(ms)")]
	public int duration;

	[Label("是否可使用技能")]
	public bool allowUseSkill;

	[Label("是否可移动")]
	public bool allowMove;

	[Label("是否要播放指定动作")]
	public bool isPlayAnim;

	[Label("动画状态名")]
	public string stateName;

	[Label("是否可被敌方阵营选中/碰撞")]
	public bool isCanSelected;

	[Label("预设受击效果")]
	public int knockBackId;

	[Label("冲击力")]
	public int knockBackForce;

	[Label("是否修改受击曲线")]
	public bool isModifyKnockBackConfig;

	[Label("被击单位朝向")]
	public TDamageElementParams.EEntityRotateType entityRotateType;

	[Label("受击位移方向")]
	public TDamageElementParams.EDamageRotateType rotateType;

	[Label("位移方向旋转角度")]
	public float displacementRotation;

	[Label("地面曲线修正系数(时间|高度|距离)")]
	public Vector3 groundCurveRatio = Vector3.one;

	[Label("空中曲线修正系数(时间|高度|距离)")]
	public Vector3 airCurveRatio = Vector3.one;

	[Label("是否限制击飞高度")]
	public bool isLimitHeight;

	[Label("击飞高度限制值")]
	public float limitHeight = 1.22f;

	[Label("高度限制时的下落速度")]
	public float limitFallSpeed = 0.1f;

	public bool disableBoneShake;

	[Label("抖动幅度")]
	public MyFloat amp;

	[Label("位移曲线")]
	public AnimationCurve forwardCurve;

	[Label("高度位移曲线")]
	public AnimationCurve heightCurve;

	[Label("水平位移曲线")]
	public AnimationCurve horizontalCurve;

	public override EElementType EElementType => EElementType.PartyState;

	public override Type RuntimeType => typeof(PartyStateElement);
}
