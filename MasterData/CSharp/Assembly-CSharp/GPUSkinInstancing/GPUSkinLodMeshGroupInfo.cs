using System;
using System.Collections.Generic;

namespace GPUSkinInstancing;

[Serializable]
public class GPUSkinLodMeshGroupInfo
{
	public int lodLevel;

	public string skeletonLayoutHash;

	public List<GPUSkinMeshGroup> meshGroups;
}
