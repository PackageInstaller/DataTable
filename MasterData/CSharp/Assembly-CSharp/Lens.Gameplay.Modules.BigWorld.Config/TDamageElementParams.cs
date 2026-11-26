using System;
using System.Collections.Generic;
using System.ComponentModel;
using Azur.Core.MMap;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("伤害")]
[AzurConfigInterface(typeof(IConfigTDamageElementParams))]
public class TDamageElementParams : TElementParams, IDamageElementParams
{
	public enum DamageMinimunValueType
	{
		[Description("无最小值保护")]
		None,
		[Description("特殊最小值保护")]
		SpecialMinimunValue
	}

	public enum EDamageRotateType
	{
		[Description("不转向")]
		None,
		[Description("朝向攻击者")]
		TowardAttacker,
		[Description("攻击者的面向")]
		AttackerForward,
		[Description("朝向当前英雄")]
		ForwardToControlHero
	}

	public enum EEntityRotateType
	{
		[Description("朝向攻击者")]
		TowardAttacker,
		[Description("背向攻击者")]
		OppositeAttacker,
		[Description("攻击者的面向")]
		AttackerForward,
		[Description("攻击者的背向")]
		AttackerBackward,
		[Description("不转向")]
		None,
		[Description("朝向当前英雄")]
		ForwardToControlHero
	}

	public enum HitType
	{
		None,
		Left,
		Right
	}

	public enum EDamageSourceType
	{
		Attacker,
		Target,
		Source
	}

	[Serializable]
	public class CollectionDamageValue1 : ICollectionDamageConfig1
	{
		public WorldConst.BreakItemToolType toolType;

		public int damageRate = 10000;

		public int dropRate = 10000;

		int ICollectionDamageConfig1.toolType => (int)toolType;

		int ICollectionDamageConfig1.damageRate => dropRate;
	}

	[Serializable]
	public class CollectionDamageValue2 : ICollectionDamageConfig2
	{
		public int id = -1;

		public int damageRate = 10000;

		public int dropRate = 10000;

		int ICollectionDamageConfig2.id => id;

		int ICollectionDamageConfig2.damageRate => damageRate;
	}

	public EDamageSourceType damageSourceType;

	[Label("将攻击者设置为自身")]
	public bool setAttackerToSelf;

	[Label("伤害类型")]
	public EDamageType damageType = EDamageType.All;

	[Label("属性类型")]
	public EDamageElementalType damageElementalType;

	[Label("弱点伤害倍率(万分\ufffd?)")]
	public int weakBreakDamageRate = 10000;

	public DamageMinimunValueType damageMinimunValueType;

	public float minimunHpValue;

	public int burstId = 1;

	[Label("物理百分比穿\ufffd?")]
	public int armerPenetration;

	[Label("魔法百分比穿\ufffd?")]
	[HideInInspector]
	public int magicPenetration;

	[Label("忽略受/承伤事件")]
	public bool ignoreDamageEvent;

	[Label("吸血系数")]
	public int leech;

	[Label("反弹")]
	public int rebound;

	[Label("属性计算系\ufffd?")]
	public int elementCalFactor;

	[Label("回复增幅")]
	public int healUp;

	[Label("物理计算系数")]
	public int physicalRatio;

	[Label("魔法计算系数")]
	[HideInInspector]
	public int magicRatio;

	public bool mercy;

	[Label("受击位移方向")]
	public EDamageRotateType rotateType;

	[HideInInspector]
	public int rotateOffset;

	[Label("受击动画方向")]
	public HitType hitType;

	[Label("预设受击效果")]
	public int knockBackId;

	[Label("冲击\ufffd?")]
	public int knockBackForce;

	[Label("抖动幅度")]
	public MyFloat amp;

	[Label("打击\ufffd?")]
	public int interruptPriority;

	[HideInInspector]
	public bool useShake;

	[Label("可触发Break")]
	public bool useOneBreak;

	[Label("可触发反制技")]
	public bool useCountermeasures;

	public HeroReboundBehaviorData.ReboundType reboundType;

	[Label("可触发反制技")]
	public bool hitIgnoreTimeScale;

	[Label("受击特效使用配置高度")]
	public bool useConfigHeight;

	[Label("受击特效高度")]
	public float damageEffectHeight;

	public int fxRandomID;

	public int recoverSP;

	public int petRecoverSP;

	public int recoverInterval = 9999;

	[Label("是否修改受击曲线")]
	public bool isModifyKnockBackConfig;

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

	[Label("被击单位朝向")]
	public EEntityRotateType entityRotateType;

	[Label("位移方向旋转角度")]
	public float displacementRotation;

	[HideInInspector]
	public TKnockBackParams knockBackParams = new TKnockBackParams();

	[HideInInspector]
	public int function_3;

	public bool disableBoneShake;

	public bool disableFlash;

	[Label("采集物额外伤害")]
	public bool collectionDamage;

	[Label("采集物伤害倍率配置一")]
	public List<CollectionDamageValue1> collectionDamageConfigs1 = new List<CollectionDamageValue1>();

	[Label("采集物伤害倍率配置二")]
	public List<CollectionDamageValue2> collectionDamageConfigs2 = new List<CollectionDamageValue2>();

	public override EElementType EElementType => EElementType.DamageElement;

	public override Type RuntimeType => typeof(DamageElement);

	int IDamageElementParams.damageType => (int)damageType;

	int IDamageElementParams.damageElementalType => (int)damageElementalType;

	int IDamageElementParams.armerPenetration => armerPenetration;

	int IDamageElementParams.magicPenetration => magicPenetration;

	float IDamageElementParams.physicalRatio => physicalRatio;

	float IDamageElementParams.magicRatio => magicRatio;

	int IDamageElementParams.elementCalFactor => elementCalFactor;

	float IDamageElementParams.weakBreakDamageRate => weakBreakDamageRate;

	int IDamageElementParams.rebound => rebound;

	int IDamageElementParams.leech => leech;

	bool IDamageElementParams.mercy => mercy;

	int IDamageElementParams.minimunHpValue => (int)minimunHpValue;

	int IDamageElementParams.damageMinimunValueType => (int)damageMinimunValueType;

	bool IDamageElementParams.collectionDamage => collectionDamage;

	IReadOnlyList<ICollectionDamageConfig1> IDamageElementParams.collectionDamageConfigs1 => collectionDamageConfigs1;

	IReadOnlyList<ICollectionDamageConfig2> IDamageElementParams.collectionDamageConfigs2 => collectionDamageConfigs2;

	public int GetRealFunctionId()
	{
		return baseIntParams.get_Item(1);
	}
}
