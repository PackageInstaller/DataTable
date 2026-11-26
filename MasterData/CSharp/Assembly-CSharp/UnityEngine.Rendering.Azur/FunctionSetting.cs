using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FunctionSetting
{
	public virtual string title => GetType().Name;

	public virtual void Update(GameObject obj, WeatherTimes weatherTimes)
	{
	}

	public virtual void OnCalibration()
	{
	}
}
