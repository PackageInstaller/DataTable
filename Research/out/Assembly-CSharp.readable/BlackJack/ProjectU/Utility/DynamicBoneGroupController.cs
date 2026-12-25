using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class DynamicBoneGroupController : MonoBehaviour
{
	public List<DynamicBoneDesc> BoneDescList = new List<DynamicBoneDesc>
	{
		new DynamicBoneDesc
		{
			DescName = "StandBy"
		}
	};

	public void SetBoneStateEnable(string p1, bool p2)
	{
		DynamicBoneDesc dynamicBoneDesc = null;
		foreach (DynamicBoneDesc boneDesc in BoneDescList)
		{
			if (boneDesc.DescName == p1)
			{
				dynamicBoneDesc = boneDesc;
				break;
			}
		}
		if (dynamicBoneDesc == null)
		{
			return;
		}
		foreach (DynamicBone bone in dynamicBoneDesc.BoneList)
		{
			if ((bool)bone)
			{
				bone.enabled = p2;
			}
		}
	}

	public void SetStandByEnable(bool p1)
	{
		SetBoneStateEnable("StandBy", p1);
	}
}
