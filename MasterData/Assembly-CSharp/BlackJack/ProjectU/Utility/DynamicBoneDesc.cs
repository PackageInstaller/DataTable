using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Utility;

[Serializable]
public class DynamicBoneDesc
{
	public string DescName;

	public List<DynamicBone> BoneList = new List<DynamicBone>();
}
