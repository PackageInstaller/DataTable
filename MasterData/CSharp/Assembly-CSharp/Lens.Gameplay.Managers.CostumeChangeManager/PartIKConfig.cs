using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class PartIKConfig : ScriptableObject
{
	[Serializable]
	public class ClothChainInfo
	{
		public IKEffectBoneInfo[] bones;
	}

	[Serializable]
	public class IKEffectBoneInfo
	{
		public int boneHash;

		public Vector3 restEuler;

		public Vector3 angleOffsetEuler;

		public float segInfluence = 1f;
	}

	public string partName;

	public ClothChainInfo[] lEffectChains;

	public ClothChainInfo[] rEffectChains;

	public ClothChainInfo[] mEffectChains;

	public float clothBendInfluence = 1f;

	public float clothPitchDeadZone = 0.5f;

	public float leftPostIkToClothScale = 1f;

	public float rightPostIkToClothScale = 1f;

	public float clothWeightFadeSpeed = 5f;

	public float middleBlendPower = 1f;
}
