using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

[CreateAssetMenu(fileName = "StockingsLegBoneData", menuName = "丝袜骨骼数据/创建丝袜骨骼数据", order = 1)]
public class BoneMappingConfig : ScriptableObject
{
	[Header("左腿数据")]
	public StockingsLegBoneGroup leftLeg = new StockingsLegBoneGroup();

	[Header("右腿数据")]
	public StockingsLegBoneGroup rightLeg = new StockingsLegBoneGroup();

	[Header("骨骼记录数据")]
	public List<StockingsBoneAnimData> BoneAnimsData = new List<StockingsBoneAnimData>();

	public void FormatBonePath()
	{
		for (int i = 0; i < leftLeg.secBones.Length; i++)
		{
			string text = leftLeg.secBones[i];
			if (!text.StartsWith("Global/Hips/LeftUpLeg/"))
			{
				leftLeg.secBones[i] = "Global/Hips/LeftUpLeg/" + text;
			}
		}
		foreach (StockingsBoneData sourceBone in leftLeg.sourceBones)
		{
			for (int j = 0; j < sourceBone.boneTransforms.Length; j++)
			{
				string text2 = sourceBone.boneTransforms[j];
				if (!text2.StartsWith("Global/Hips/LeftUpLeg/"))
				{
					sourceBone.boneTransforms[j] = "Global/Hips/LeftUpLeg/" + text2;
				}
			}
		}
		foreach (StockingsBoneData targetBone in leftLeg.targetBones)
		{
			for (int k = 0; k < targetBone.boneTransforms.Length; k++)
			{
				string text3 = targetBone.boneTransforms[k];
				if (!text3.StartsWith("Global/Hips/LeftUpLeg/"))
				{
					targetBone.boneTransforms[k] = "Global/Hips/LeftUpLeg/" + text3;
				}
			}
		}
		for (int l = 0; l < rightLeg.secBones.Length; l++)
		{
			string text4 = rightLeg.secBones[l];
			if (!text4.StartsWith("Global/Hips/RightUpLeg/"))
			{
				rightLeg.secBones[l] = "Global/Hips/RightUpLeg/" + text4;
			}
		}
		foreach (StockingsBoneData sourceBone2 in rightLeg.sourceBones)
		{
			for (int m = 0; m < sourceBone2.boneTransforms.Length; m++)
			{
				string text5 = sourceBone2.boneTransforms[m];
				if (!text5.StartsWith("Global/Hips/RightUpLeg/"))
				{
					sourceBone2.boneTransforms[m] = "Global/Hips/RightUpLeg/" + text5;
				}
			}
		}
		foreach (StockingsBoneData targetBone2 in rightLeg.targetBones)
		{
			for (int n = 0; n < targetBone2.boneTransforms.Length; n++)
			{
				string text6 = targetBone2.boneTransforms[n];
				if (!text6.StartsWith("Global/Hips/RightUpLeg/"))
				{
					targetBone2.boneTransforms[n] = "Global/Hips/RightUpLeg/" + text6;
				}
			}
		}
	}
}
