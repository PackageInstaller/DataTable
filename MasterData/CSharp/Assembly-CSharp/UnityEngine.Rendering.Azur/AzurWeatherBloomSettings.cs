using Lens.Gameplay.Internal;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurWeatherBloomSettings : AzurQualityBase
{
	public const string WeatherBloom = "WeatherBloom";

	public QualityItemFloat bloomIntensity = new QualityItemFloat(3f);

	public QualityItemFloat bloomIntensityUI = new QualityItemFloat(2f);

	public override void ConfigureDefaults(QualityAgent agent)
	{
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterFloat(bloomIntensity, 0f, 5f, "bloomIntensity", (QualityItemFloat x) =>
		{
			PipelineAssetManager current = PipelineAssetManager.Current;
			if (current != null && current.PipelineManagerType == EPipelineManagerType.Scene)
			{
				current.SetBloomIntensity(x);
			}
		});
		agent.RegisterFloat(bloomIntensityUI, 0f, 5f, "bloomIntensityUI", (QualityItemFloat x) =>
		{
			PipelineAssetManager current = PipelineAssetManager.Current;
			if (current != null && current.PipelineManagerType == EPipelineManagerType.UI)
			{
				current.SetBloomIntensity(x);
			}
		});
	}
}
