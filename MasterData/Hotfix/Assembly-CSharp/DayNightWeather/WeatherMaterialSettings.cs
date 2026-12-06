using System;
using System.Collections.Generic;

namespace DayNightWeather;

[Serializable]
public class WeatherMaterialSettings
{
	public List<WeatherMaterialOverride> materialOverrides = new List<WeatherMaterialOverride>();

	public void KPIGNJEPNJN(int CCFNJIAIHMB)
	{
		if (materialOverrides == null)
		{
			materialOverrides = new List<WeatherMaterialOverride>();
		}
		while (materialOverrides.Count < CCFNJIAIHMB)
		{
			materialOverrides.Add(new WeatherMaterialOverride());
		}
		while (materialOverrides.Count > CCFNJIAIHMB)
		{
			materialOverrides.RemoveAt(materialOverrides.Count - 1);
		}
	}
}
