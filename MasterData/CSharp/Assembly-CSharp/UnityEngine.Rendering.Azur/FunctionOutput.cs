using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FunctionOutput
{
	public virtual void Mul(float mul)
	{
	}

	public virtual void Mix(FunctionOutput output, float weight)
	{
	}

	public virtual void Update(GameObject obj, FunctionSetting setting, WeatherTimes times, bool isNull)
	{
	}
}
