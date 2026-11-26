using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SpecialStateBehaviorData : SkillBehaviorData
{
	public enum SpecialState
	{
		[Description("免疫打断")]
		ImmInterrupt = 2,
		[Description("免疫控制")]
		ImmControl = 4,
		[Description("免疫伤害")]
		ImmAnyDamage = 8
	}

	public enum ESpecialStateBehaviorType
	{
		[Description("免疫状态")]
		Immune,
		[Description("修改属性")]
		ChangeProperty,
		[Description("注入元素")]
		InjectElement,
		[Description("无视重力")]
		IgnoreGravity,
		[Description("修改重力")]
		ChangeGravity,
		[Description("无视单位碰撞")]
		IgnoreCollision,
		[Description("结束战斗最后一击特效")]
		FinishFinalKillEffect,
		[Description("竖直rootMotion生效")]
		PauseGroundConstraint,
		[Description("隐藏模型")]
		HideModel,
		[Description("修改挂载特效显隐")]
		ChangeEffectActive,
		[Description("无视单位、障碍物、空气墙碰撞")]
		IgnoreAirWall,
		[Description("无视单位、障碍物碰撞")]
		IgnoreObstacle,
		[Description("开启头部IK")]
		OpenHeadIK,
		[Description("显示技能吟唱进度")]
		ShowSkillProcessBar,
		[Description("修改挂点朝向(用于预警和发射器)")]
		ModifyBindPoint,
		[Description("修改模型mesh显隐")]
		ChangeMeshActive,
		[Description("屏蔽震屏效果")]
		IgnoreCameraShake,
		[Description("触发引导")]
		TriggerGuideById,
		[Description("触发强制Break")]
		TriggerForceBreak,
		[Description("强制切换主控英雄")]
		ForceChangeMainHero,
		[Description("清除反击数据")]
		ClearCounterActionData,
		[Description("修改反击阈值")]
		ModifyCounterActionThreshold,
		[Description("强制开启滑动")]
		ForceOpenSlide,
		[Description("修改反击值维持持续时间(毫秒)")]
		ModifyAiCAValueKeepDuration,
		[Description("关闭部份骨骼抖动")]
		ForbiddenBoneShake,
		[Description("解除水域限制")]
		RelieveWaterAreaRestrictions,
		[Description("触发剧情")]
		TriggerStoryById,
		[Description("触发溶解")]
		PlaySolveEffectEx,
		[Description("合轴点设置")]
		SwapCancel,
		[Description("隐藏UI")]
		HideUI
	}

	public enum SwapCancelPointType
	{
		[Description("完整周期")]
		FullCycle,
		[Description("开始点")]
		StartPoint,
		[Description("结束点")]
		EndPoint
	}

	public enum EHideUIFlag
	{
		None = 0,
		[Description("血条")]
		FloatingBar = 1,
		[Description("飘字")]
		DamageText = 2,
		[Description("2D UI")]
		UI2D = 4,
		[Description("全部")]
		All = 7
	}

	[Serializable]
	public struct BindBoneInfo
	{
		public bool enable;

		public float eurAngle;

		public float maxAngle;

		public float minAngle;
	}

	public enum EModifyBindBoneType
	{
		[Description("旋转特定角度")]
		ModifyRot,
		[Description("转向目标")]
		LookAtTarget
	}

	public SpecialState specialState;

	public ESpecialStateBehaviorType specialStateType;

	public EBattlePropertyType battlePropertyType = EBattlePropertyType.InterruptionLevel;

	public int intParam;

	public int intParam1;

	public bool boolParam;

	public bool boolParam1;

	public float floatParam;

	public MyCurve gravityCurve;

	public string stringParam;

	public int guideId;

	public bool useOverrideLookIKAngle;

	public List<float> lookatIKAngle;

	public int storyId;

	public int worldMapId;

	public int monsterIdx;

	public bool useMonsterRotation;

	public Vector3 position;

	public Vector3 eulerAngle;

	public int centerType;

	public BindBoneInfo xBindBoneInfo;

	public BindBoneInfo yBindBoneInfo;

	public BindBoneInfo zBindBoneInfo;

	public int exitBlendTime = 1000;

	public string bindBoneName;

	public EModifyBindBoneType modifyBindBoneType;

	public override Type runtimeType => typeof(SpecialStateBehavior);

	public override Type runtimeRemoteType => typeof(RemoteSpecialStateBehavior);

	public override bool runOnRemote => true;
}
