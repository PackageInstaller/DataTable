using Gameplay.World.DensityLevelMarker.Runtime;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Modules.Azur;

public class AOIQualityAgent : AzurQualityBase
{
	public QualityItemEnum<EAOIDistQuality> AOIMoblieLevel = new QualityItemEnum<EAOIDistQuality>(EAOIDistQuality.Mid);

	public QualityItemInt AOIVisibleRange = new QualityItemInt(35);

	public QualityItemInt EnemyVisibleRange = new QualityItemInt(35);

	public QualityItemInt InvisibleDist = new QualityItemInt(5);

	public QualityItemInt InvisibleHeight = new QualityItemInt(50);

	public QualityItemEnum<DensityLevelMarkerData.EDensitySettingLevel> NpcDensityLevel = new QualityItemEnum<DensityLevelMarkerData.EDensitySettingLevel>(DensityLevelMarkerData.EDensitySettingLevel.Low);

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterEnum(AOIMoblieLevel, "AOI移动端等级", (QualityItemEnum<EAOIDistQuality> x) =>
		{
			SetParams();
		});
		agent.RegisterInt(AOIVisibleRange, 0, 200, "AOI全局可见范围", (QualityItemInt x) =>
		{
			SetParams();
		});
		agent.RegisterInt(EnemyVisibleRange, 0, 200, "AOI怪物的绝对可见范围", (QualityItemInt x) =>
		{
			SetParams();
		});
		agent.RegisterInt(InvisibleDist, 0, 20, "对象销毁的延迟时间", (QualityItemInt x) =>
		{
			SetParams();
		});
		agent.RegisterInt(InvisibleHeight, 0, 200, "对象不可见的高度差", (QualityItemInt x) =>
		{
			SetParams();
		});
		agent.RegisterEnum(NpcDensityLevel, "NPC密度等级", (QualityItemEnum<DensityLevelMarkerData.EDensitySettingLevel> x) =>
		{
			SetParams();
		});
	}

	public void SetParams()
	{
		AzurWorld.AOI?.SetDefaultVisibleParam(this);
	}
}
