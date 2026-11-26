using System;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class WaterAgent : AzurQualityBase
{
	public QualityItemEnum<WaterQuality> WaterQualityItem = new QualityItemEnum<WaterQuality>();

	private static readonly string[] WaterKeywords = new string[3] { "_WATER_SHADER_LOW", "_WATER_SHADER_MEDIUM", "_WATER_SHADER_HIGH" };

	public override void ConfigureDefaults(QualityAgent agent)
	{
		WaterQualityItem.Value = WaterQuality.Medium;
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterEnum(WaterQualityItem, "Water Quality", (QualityItemEnum<WaterQuality> x) =>
		{
			string[] waterKeywords = WaterKeywords;
			for (int i = 0; i < waterKeywords.Length; i++)
			{
				Shader.DisableKeyword(waterKeywords[i]);
			}
			switch (x.Value)
			{
			case WaterQuality.Low:
				Shader.EnableKeyword("_WATER_SHADER_LOW");
				break;
			case WaterQuality.Medium:
				Shader.EnableKeyword("_WATER_SHADER_MEDIUM");
				break;
			case WaterQuality.High:
				Shader.EnableKeyword("_WATER_SHADER_HIGH");
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		});
	}

	public override void SyncAgent(QualityAgent agent)
	{
		base.SyncAgent(agent);
	}
}
