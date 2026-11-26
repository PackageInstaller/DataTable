using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class InjectToOwnElementBehaviorData : SkillBehaviorData, IElementSkillBehaviourData
{
	public enum EInjectCardType
	{
		[Description("敌方手牌")]
		Enemy,
		[Description("自己手牌")]
		Self
	}

	[Flags]
	public enum EInjectCardIndex
	{
		Index1 = 1,
		Index2 = 2,
		Index3 = 4,
		Index4 = 8,
		Index5 = 0x10,
		Index6 = 0x20,
		Index7 = 0x40,
		Index8 = 0x80
	}

	public List<string> customStrings = new List<string>();

	public List<int> customInts = new List<int>();

	public List<MyFloat> customFloats = new List<MyFloat>();

	public List<MyVector3> customVector3s = new List<MyVector3>();

	public List<Vector3Int> customVector3Ints = new List<Vector3Int>();

	public List<TElementParams> elementDataList = new List<TElementParams>();

	public EDirectInjectTargetType directInjectTargetType;

	public EEntityElementalType elementalType = EEntityElementalType.All;

	public bool removeElementOnEnd;

	public bool useSelfSource;

	public EInjectCardIndex injectCardIndex;

	public EInjectCardType injectCardType;

	public override Type runtimeType => typeof(InjectToOwnElementBehavior);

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
