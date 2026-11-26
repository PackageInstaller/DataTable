using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurWeatherSettings : AzurQualityBase
{
	public const string Weather = "Weather";

	public QualityItemInt moduleUpdateBatch = new QualityItemInt(1);

	public override void ConfigureDefaults(QualityAgent agent)
	{
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterInt(moduleUpdateBatch, 1, 20, "ModuleUpdateBatch");
	}
}
