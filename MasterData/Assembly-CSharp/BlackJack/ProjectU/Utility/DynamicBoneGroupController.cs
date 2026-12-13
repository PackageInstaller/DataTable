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

	public void SetBoneStateEnable(string _1, bool _1)
	{
		DynamicBoneDesc dynamicBoneDesc = null;
		foreach (DynamicBoneDesc boneDesc in BoneDescList)
		{
			if (boneDesc.DescName == _1)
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
				bone.enabled = _1;
			}
		}
	}

	public void SetStandByEnable(bool _1)
	{
		SetBoneStateEnable("StandBy", _1);
	}
}
