using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FunctionSeason
{
	public virtual void Evaluate(FunctionOutput output, WeatherSeason season)
	{
	}
}
