using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class InjectToTargetElementBehaviorData : SkillBehaviorData, IElementSkillBehaviourData
{
	public List<string> customStrings = new List<string>();

	public List<int> customInts = new List<int>();

	public List<MyFloat> customFloats = new List<MyFloat>();

	public List<MyVector3> customVector3s = new List<MyVector3>();

	public List<Vector3Int> customVector3Ints = new List<Vector3Int>();

	public bool useIndicator;

	public int toOwnMaxCount;

	public ECollisionLayer collisionLayer;

	public Color color;

	public Vector3 position;

	public Vector3 size;

	public float radius;

	public float collideHeight;

	public float dmgTxtHeight;

	public int lockType;

	public int injectionMoveType;

	public bool isOpposite;

	public int interval;

	public float speed;

	public int maxTargetCount;

	public int collisionType;

	public ETargetType targetType;

	public bool enableCutGrass;

	public int cutGrassMaxNum = 20;

	public float cutGrassMaxRatio = 1f;

	public List<TElementParams> elementBaseDatas = new List<TElementParams>();

	public List<TElementParams> toOwnElementBaseDatas = new List<TElementParams>();

	public override Type runtimeType => typeof(InjectToTargetElementBehavior);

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
