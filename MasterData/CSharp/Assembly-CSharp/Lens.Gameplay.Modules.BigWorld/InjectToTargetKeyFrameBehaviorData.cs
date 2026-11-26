using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class InjectToTargetKeyFrameBehaviorData : SkillBehaviorData, IElementSkillBehaviourData
{
	[Serializable]
	[AzurConfigTargetTypeName("ConfigKeyFrameData_InjectToTargetKeyFrameBehaviorData")]
	public class KeyFrameData
	{
		public int frame;

		public Vector3 position;

		public Vector3 size;

		public float angle;

		public Vector3 vecParam;
	}

	public List<string> customStrings = new List<string>();

	public List<int> customInts = new List<int>();

	public List<MyFloat> customFloats = new List<MyFloat>();

	public List<MyVector3> customVector3s = new List<MyVector3>();

	public List<Vector3Int> customVector3Ints = new List<Vector3Int>();

	public string selectedStateName;

	public string selectedClipName;

	public string effectPath;

	public ECollisionLayer collisionLayer;

	public EEntityElementalType elementalType = EEntityElementalType.All;

	public int toOwnInterval;

	public int toOwnMaxCount;

	public int lockType;

	public ETargetType targetType;

	public int maxTotalCount;

	public int maxTargetCount;

	public int interval;

	public List<KeyFrameData> keyFrameDatas = new List<KeyFrameData>();

	public List<TElementParams> elementBaseDatas = new List<TElementParams>();

	public List<TElementParams> toOwnElementBaseDatas = new List<TElementParams>();

	public int damageEffectId;

	public List<DetectCountStruct> detectCountStructs = new List<DetectCountStruct>();

	public bool verticalFollowTarget;

	public float verticalAngleUpLimit;

	public float verticalAngleDownLimit;

	public bool enableCutGrass;

	public int cutGrassMaxNum = 20;

	public float cutGrassMaxRatio = 1f;

	public override Type runtimeType => typeof(InjectToTargetKeyFrameBehavior);

	public override bool runOnRemote => false;

	public List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		list.AddRange(elementBaseDatas);
		list.AddRange(toOwnElementBaseDatas);
		return list;
	}

	public void CollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		foreach (TElementParams elementBaseData in elementBaseDatas)
		{
			elementBaseData?.CollectReferencedElements(referencedElements);
		}
		foreach (TElementParams toOwnElementBaseData in toOwnElementBaseDatas)
		{
			toOwnElementBaseData?.CollectReferencedElements(referencedElements);
		}
	}
}
