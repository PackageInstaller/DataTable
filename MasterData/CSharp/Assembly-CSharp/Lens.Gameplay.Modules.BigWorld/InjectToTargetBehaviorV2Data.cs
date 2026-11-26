using System;
using System.Collections.Generic;
using System.ComponentModel;
using Azur.Core.MMap;
using Azur.GlobalDefine;
using Lengs.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class InjectToTargetBehaviorV2Data : SkillBehaviorData, IElementSkillBehaviourData
{
	[Serializable]
	[AzurConfigTargetTypeName("ConfigKeyFrameData_InjectToTargetBehaviorV2Data")]
	public class KeyFrameData
	{
		public int frame;

		public MyVector3 position;

		public MyVector3 size;

		public float angle;

		public MyVector3 vecParam;
	}

	public enum EInjectDirectlyTargetType
	{
		SkillLockTarget,
		NearestValidTarget,
		SkillCaster,
		Owner
	}

	public enum ELockType
	{
		Box,
		Sphere,
		Sector,
		Capsule,
		Ring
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
		SkillLockTargetBeHitPoint,
		[Description("连携技能目标点")]
		CombineBreakTarget
	}

	public ECollisionLayer collisionLayer = ECollisionLayer.Melee;

	public int interval;

	public int toOwnInterval;

	public int toOwnMaxCount;

	public int maxTargetCount;

	public ETargetType targetType = ETargetType.Enemy;

	public EEntityElementalType elementalType = EEntityElementalType.All;

	public string bindTransformName = "";

	public MyVector3 size = MyVector3.zero;

	public MyVector3 euler = MyVector3.zero;

	public MyVector3 offset = MyVector3.zero;

	public EElementInjectType injectType;

	public ELockType lockType;

	public EInjectDirectlyTargetType injectDirectlyTargetType;

	public List<KeyFrameData> keyFrameDatas = new List<KeyFrameData>();

	public bool unFollow;

	public List<int> elementIds = new List<int>();

	public List<int> toOwnElements = new List<int>();

	public List<TElementParams> elementIdDatas = new List<TElementParams>();

	public List<TElementParams> toOwnElementDatas = new List<TElementParams>();

	public int damageEffectId;

	public EPositionType positionType;

	public MyVector3 noTargetOffset;

	public bool toGround;

	public float ringAngle = 360f;

	public bool preventRemote;

	public bool useSelfSource;

	public List<DetectCountStruct> detectCountStructs = new List<DetectCountStruct>();

	public bool verticalFollowTarget;

	public float verticalAngleUpLimit;

	public float verticalAngleDownLimit;

	public bool useRaycast;

	public MyVector3 raycastLaunchOffset = MyVector3.zero;

	public MyVector3 raycastLaunchEuler = MyVector3.zero;

	public ELayerBit raycastLayerMask = ELayerBit.All;

	public float onGroundMaxHeight;

	public float onGroundMinHeight;

	public bool enableCutGrass;

	public int cutGrassMaxNum = 20;

	public float cutGrassMaxRatio = 1f;

	public override Type runtimeType => typeof(InjectToTargetBehaviorV2);

	public override bool runOnRemote => false;

	public List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		list.AddRange(elementIdDatas);
		list.AddRange(toOwnElementDatas);
		return list;
	}

	public void CollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		foreach (TElementParams elementIdData in elementIdDatas)
		{
			elementIdData?.CollectReferencedElements(referencedElements);
		}
		foreach (TElementParams toOwnElementData in toOwnElementDatas)
		{
			toOwnElementData?.CollectReferencedElements(referencedElements);
		}
	}

	public override void CollectReferencedEffects(HashSet<string> mediaPackNames)
	{
		base.CollectReferencedEffects(mediaPackNames);
	}
}
