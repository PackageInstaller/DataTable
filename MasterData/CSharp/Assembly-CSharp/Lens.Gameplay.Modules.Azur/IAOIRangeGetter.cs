using Gameplay.World.DensityLevelMarker.Runtime;

namespace Lens.Gameplay.Modules.Azur;

public interface IAOIRangeGetter
{
	int GetAOIVisibleRange();

	int GetEnemyVisibleRange();

	int GetEnemyInvisibleDist();

	DensityLevelMarkerData.EDensitySettingLevel GetNpcLevel();

	void RefreshParam();

	AOIQualityData GetQualityData();
}
