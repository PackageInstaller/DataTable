using AzurEngine.Streaming.Utils;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurLodSettings : AzurQualityBase
{
	public QualityItemInt LODLevel = new QualityItemInt();

	public QualityItemFloat LODBias = new QualityItemFloat(1f);

	public QualityItemInt BrgMaxLodLevel = new QualityItemInt();

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterInt(LODLevel, 0, 5, "Max Lod Level", (QualityItemInt x) =>
		{
			QualitySettings.maximumLODLevel = LODLevel;
		}, () => QualitySettings.maximumLODLevel);
		agent.RegisterFloat(LODBias, 0.1f, 2f, "Lod Bias", (QualityItemFloat x) =>
		{
			QualitySettings.lodBias = LODBias;
		}, () => QualitySettings.lodBias);
		agent.RegisterInt(BrgMaxLodLevel, 0, 2, "Brg Max Lod Level", (QualityItemInt x) =>
		{
			LoaderConfigs.BrgMaxLodLevel = BrgMaxLodLevel;
		}, () => LoaderConfigs.BrgMaxLodLevel);
	}
}
