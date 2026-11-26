using System.Collections.Generic;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildCropNxNData : IClass
{
	public HomeBuildCropData m_homeBuildCropData;

	public uint mainBuildGuid;

	public List<uint> followedBuildGuidList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_homeBuildCropData = null;
		mainBuildGuid = 0u;
		followedBuildGuidList.Clear();
		followedBuildGuidList = null;
	}

	public void Populate(HomeBuildCropData parentHomeBuildCropData, WorldMapBuildCrop serverData)
	{
		m_homeBuildCropData = parentHomeBuildCropData;
		mainBuildGuid = serverData.mainBuildGuid;
		if (followedBuildGuidList == null)
		{
			followedBuildGuidList = new List<uint>();
		}
		followedBuildGuidList.Clear();
		if (serverData.followerBuildGuids != null)
		{
			followedBuildGuidList.AddRange(serverData.followerBuildGuids);
		}
	}

	public bool GetIsNxNPlantRootBuild()
	{
		return m_homeBuildCropData.parent.guid == mainBuildGuid;
	}
}
