using System;
using Lens.Gameplay.Managers.Avatar.PoseTools;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class MorphSetDnaAsset : ScriptableObject
{
	[Serializable]
	public class DNASizeAdjustment
	{
		public float heightRatio = 1f;

		public float massRatio = 1f;

		public float radiusRatio = 1f;
	}

	[Serializable]
	public class DNAMorphSet
	{
		public string dnaEntryName;

		public BonePose poseZero;

		public BonePose poseOne;

		public string blendShapeZero;

		public string blendShapeOne;

		public DNASizeAdjustment sizeZero;

		public DNASizeAdjustment sizeOne;
	}

	public int dnaTypeHash;

	[Tooltip("Always apply this bone pose")]
	public BonePose startingPose;

	[Tooltip("Always apply this blendshape")]
	public string startingBlendShape;

	public DNAMorphSet[] dnaMorphs;

	private void OnEnable()
	{
		if (dnaMorphs == null)
		{
			dnaMorphs = new DNAMorphSet[0];
		}
	}
}
