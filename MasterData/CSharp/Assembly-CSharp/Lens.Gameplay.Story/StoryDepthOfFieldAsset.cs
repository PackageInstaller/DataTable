using Lens.Gameplay.Tools;

namespace Lens.Gameplay.Story;

public class StoryDepthOfFieldAsset : DepthOfFieldAsset
{
	public StoryDepthOfFieldAsset(DepthOfFieldAsset asset)
	{
		mode = asset.mode;
		gaussianStart = asset.gaussianStart;
		gaussianEnd = asset.gaussianEnd;
		gaussianMaxRadius = asset.gaussianMaxRadius;
		highQualitySampling = asset.highQualitySampling;
		focusDistance = asset.focusDistance;
		aperture = asset.aperture;
		focalLength = asset.focalLength;
		bladeCount = asset.bladeCount;
		bladeCurvature = asset.bladeCurvature;
		bladeRotation = asset.bladeRotation;
		isEnableAdvanceParam = asset.isEnableAdvanceParam;
		iterNum = asset.iterNum;
		transit = asset.transit;
		nearFocusStart = asset.nearFocusStart;
		nearFocusEnd = asset.nearFocusEnd;
		farFocusStart = asset.farFocusStart;
		farFocusEnd = asset.farFocusEnd;
		nearSampleCount = asset.nearSampleCount;
		nearMaxRadius = asset.nearMaxRadius;
		farSampleCount = asset.farSampleCount;
		farMaxRadius = asset.farMaxRadius;
	}

	public StoryDepthOfFieldAsset()
	{
	}
}
