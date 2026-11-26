using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public abstract class WeatherBaseModule : MonoBehaviour
{
	public EWeatherGroup groupType;

	protected RealWeatherController controller;

	protected abstract FunctionSetting setting { get; }

	protected abstract FunctionOutput output { get; }

	protected abstract FunctionSeason season { get; }

	public bool isNull { get; private set; }

	protected virtual bool beyondTheme { get; set; }

	public virtual int Priority => 10;

	public int ThemeCount
	{
		get
		{
			FunctionTheme theme;
			return TryGetTheme(0, out theme);
		}
	}

	public virtual void OnRegisterComponents(RealWeatherController ctrl)
	{
	}

	protected virtual void OnEnable()
	{
		if ((object)controller == null)
		{
			controller = RealWeather.getCurrentWeatherController();
			if ((object)controller == null)
			{
				Debug.LogWarning("[WeatherBaseModule] " + name + " OnEnable: no active RealWeatherController found, module will not be registered.", this);
			}
			else
			{
				controller.AddModule(this);
			}
		}
	}

	protected virtual void OnDisable()
	{
		if ((object)controller != null)
		{
			controller.RemoveModule(this);
			controller = null;
		}
	}

	public void ResetController(RealWeatherController newController)
	{
		controller = newController;
	}

	public void UpdateSetting(WeatherTimes time)
	{
		setting?.Update(gameObject, time);
	}

	public virtual void UpdateInput(int lastWeatherId, int curWeatherId, float lerpPercent, WeatherTimes time)
	{
		int num = TryGetTheme(0, out var theme);
		if (num <= 0)
		{
			output?.Mul(0f);
			isNull = true;
			return;
		}
		output.Mul(0f);
		bool flag = false;
		using (new WeatherProfilerScope("Themes"))
		{
			if (beyondTheme)
			{
				flag = true;
				theme.Evaluate(time.animTime);
				if (theme.output != null && output != null)
				{
					output.Mix(theme.output, 1f);
				}
			}
			else
			{
				float num2 = 0f;
				for (int i = 0; i < num; i++)
				{
					FunctionTheme theme2 = ((i == 0) ? theme : null);
					if (i != 0)
					{
						TryGetTheme(i, out theme2);
					}
					if (theme2 == null)
					{
						continue;
					}
					float a = ((theme2.cachedThemeId >= 0 && theme2.cachedThemeId == lastWeatherId) ? 1f : 0f);
					float b = ((theme2.cachedThemeId >= 0 && theme2.cachedThemeId == curWeatherId) ? 1f : 0f);
					theme2.weight = Mathf.Lerp(a, b, lerpPercent);
					if (!(theme2.weight <= 0.001f))
					{
						num2 += theme2.weight;
						flag = true;
						theme2.Evaluate(time.animTime);
						if (theme2.output != null && output != null)
						{
							output.Mix(theme2.output, theme2.weight);
						}
					}
				}
				if (flag && num2 > 0f && Mathf.Abs(num2 - 1f) > 1E-06f)
				{
					output.Mul(1f / num2);
				}
			}
		}
		isNull = !flag;
		OnCalibration();
	}

	public virtual void UpdateInput(string lastWeather, string curWeather, float lerpPercent, WeatherTimes time)
	{
		int lastWeatherId = -1;
		int curWeatherId = -1;
		if (controller != null)
		{
			lastWeatherId = controller.GetThemeId(lastWeather);
			curWeatherId = controller.GetThemeId(curWeather);
		}
		UpdateInput(lastWeatherId, curWeatherId, lerpPercent, time);
	}

	public void CacheThemeIds(Dictionary<string, int> map)
	{
		int num = TryGetTheme(0, out var _);
		for (int i = 0; i < num; i++)
		{
			TryGetTheme(i, out var theme2);
			if (theme2 != null)
			{
				theme2.cachedThemeId = ((!string.IsNullOrEmpty(theme2.themeName) && map.TryGetValue(theme2.themeName, out var value)) ? value : (-1));
			}
		}
	}

	public virtual void UpdateOutput(WeatherTimes time)
	{
	}

	public void UpdateSeason(WeatherSeason time)
	{
		season?.Evaluate(output, time);
	}

	public virtual void UpdateVolume()
	{
	}

	public void ResetTheme(string themeName)
	{
		int num = TryGetTheme(0, out var _);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				TryGetTheme(i, out var theme2);
				theme2.weight = ((theme2.themeName == themeName) ? 1 : 0);
			}
		}
	}

	public abstract FunctionTheme AddTheme(string title);

	public abstract void RemoveTheme(FunctionTheme theme);

	public abstract int TryGetTheme(int i, out FunctionTheme theme);

	public FunctionTheme GetTheme(int i)
	{
		TryGetTheme(i, out var theme);
		return theme;
	}

	public virtual void OnCalibration()
	{
	}
}
