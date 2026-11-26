using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SetLockTargetBehaviorData : SkillBehaviorData, IElementSkillBehaviourData
{
	[Serializable]
	[AzurConfigTargetTypeName("ConfigKeyFrameData_SetLockTargetBehaviorData")]
	public class KeyFrameData
	{
		public int frame;

		public Vector3 position;

		public Vector3 size;

		public float angle;

		public Vector3 vecParam;
	}

	public List<KeyFrameData> keyFrameDatas = new List<KeyFrameData>();

	public bool setWhenTargetNotNull;

	public bool onlyWhenTargetDyingOrDead;

	public bool excludePet;

	public bool lowerPriorityIfSelected;

	public ETargetType targetType = ETargetType.Enemy;

	public List<ELockConditionType> lockConditionType = new List<ELockConditionType>();

	public float angle;

	public float range;

	public float alertRange;

	public float useDirection;

	public bool checkAngle;

	public Vector3 offset;

	public bool useCacheTargetPosition;

	public List<TElementParams> elementDataList = new List<TElementParams>();

	public bool cacheTargetPosition;

	public ELockSelectTargetType lockSelectTargetType;

	public override Type runtimeType => typeof(SetLockTargetBehavior);

	public override bool runOnRemote => false;

	public List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		list.AddRange(elementDataList);
		return list;
	}

	public void CollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		foreach (TElementParams elementData in elementDataList)
		{
			elementData?.CollectReferencedElements(referencedElements);
		}
	}
}
