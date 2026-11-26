using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class BlendTree : Motion
{
	public float minThresholdX;

	public float maxThresholdX;

	public float minThresholdY;

	public float maxThresholdY;

	public string blendParameterName;

	public string blendParameterName2;

	public BlendTreeType blendType;

	public bool useAutomaticThresholds;

	[SerializeReference]
	public List<Motion> childMotions = new List<Motion>();

	public List<BlendTreeChildData> childMotionData = new List<BlendTreeChildData>();

	public void RemoveMotions()
	{
	}

	public BlendTree Copy()
	{
		BlendTree blendTree = new BlendTree();
		blendTree.minThresholdX = minThresholdX;
		blendTree.maxThresholdX = maxThresholdX;
		blendTree.minThresholdY = minThresholdY;
		blendTree.maxThresholdY = maxThresholdY;
		blendTree.blendParameterName = blendParameterName;
		blendTree.blendParameterName2 = blendParameterName2;
		blendTree.blendType = blendType;
		blendTree.useAutomaticThresholds = useAutomaticThresholds;
		int count = childMotions.Count;
		blendTree.childMotions = new List<Motion>(count);
		blendTree.childMotionData = new List<BlendTreeChildData>(count);
		for (int i = 0; i < count; i++)
		{
			if (childMotions.get_Item(i) is ClipMotion clipMotion)
			{
				blendTree.childMotions.Add(clipMotion.Copy());
			}
			else if (childMotions.get_Item(i) is BlendTree blendTree2)
			{
				blendTree.childMotions.Add(blendTree2.Copy());
			}
			blendTree.childMotionData.Add(childMotionData.get_Item(i).DeepCopy());
		}
		return blendTree;
	}

	public override Motion DeepCopy()
	{
		BlendTree blendTree = new BlendTree();
		blendTree.minThresholdX = minThresholdX;
		blendTree.maxThresholdX = maxThresholdX;
		blendTree.minThresholdY = minThresholdY;
		blendTree.maxThresholdY = maxThresholdY;
		blendTree.blendParameterName = blendParameterName;
		blendTree.blendParameterName2 = blendParameterName2;
		blendTree.blendType = blendType;
		blendTree.useAutomaticThresholds = useAutomaticThresholds;
		int count = childMotions.Count;
		blendTree.childMotions = new List<Motion>(count);
		blendTree.childMotionData = new List<BlendTreeChildData>(count);
		for (int i = 0; i < count; i++)
		{
			if (childMotions.get_Item(i) is ClipMotion clipMotion)
			{
				blendTree.childMotions.Add(clipMotion.DeepCopy());
			}
			else if (childMotions.get_Item(i) is BlendTree blendTree2)
			{
				blendTree.childMotions.Add(blendTree2.DeepCopy());
			}
			blendTree.childMotionData.Add(childMotionData.get_Item(i).DeepCopy());
		}
		return blendTree;
	}
}
