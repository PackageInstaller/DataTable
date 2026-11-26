using System;
using System.Collections.Generic;
using Lens.Framework.Core;

namespace UnityEngine.Rendering.Azur;

public class RealWeather : Singleton<RealWeather>
{
	public enum ERealWeatherModType
	{
		Story,
		UIChangeTime
	}

	private RealWeatherController m_weatherController;

	private Dictionary<EWeatherGroup, RealWeatherController> m_weatherControllers = new Dictionary<EWeatherGroup, RealWeatherController>();

	private List<RealWeatherController> m_weatherControllersList = new List<RealWeatherController>();

	private static int forbiddenModUpdateFlag;

	public static bool IsWeatherActive
	{
		get
		{
			if (Singleton<RealWeather>.isInstanced && Singleton<RealWeather>.p_instance.m_weatherController != null)
			{
				return Singleton<RealWeather>.p_instance.m_weatherController.enabled;
			}
			return false;
		}
	}

	public static RealWeatherController getCurrentWeatherController()
	{
		return Singleton<RealWeather>.p_instance?.m_weatherController;
	}

	public static void Change(EWeatherType weatherType)
	{
		Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName = weatherType.ToString();
	}

	public static void SetTimeByGroup(float timeOfDay, EWeatherGroup group)
	{
		RealWeatherController weatherControllerByGroup = GetWeatherControllerByGroup(group);
		if (!(weatherControllerByGroup == null))
		{
			float num = timeOfDay % TimeDefine.DAY_TIME_MAX;
			if (weatherControllerByGroup.timeOfDay != num)
			{
				weatherControllerByGroup.timeOfDay = num;
				weatherControllerByGroup.timeOfDaySec = num * 36f;
				weatherControllerByGroup.Tick(0f);
			}
		}
	}

	public static void SetTimeTickByGroup(float tick, EWeatherGroup group)
	{
		RealWeatherController weatherControllerByGroup = GetWeatherControllerByGroup(group);
		if (!(weatherControllerByGroup == null))
		{
			weatherControllerByGroup.timeTick = tick;
			weatherControllerByGroup.timeTickCoeff = tick * 36f;
		}
	}

	public static RealWeatherController GetWeatherControllerByGroup(EWeatherGroup group)
	{
		return Singleton<RealWeather>.p_instance?.m_weatherControllers.GetValueOrDefault(group);
	}

	public static IReadOnlyList<RealWeatherController> GetControllerStack()
	{
		return Singleton<RealWeather>.p_instance?.m_weatherControllersList;
	}

	public static void Register(RealWeatherController controller, EWeatherGroup group)
	{
		if (Singleton<RealWeather>.p_instance.m_weatherControllers.TryGetValue(group, out var _))
		{
			Singleton<RealWeather>.p_instance.m_weatherControllers.set_Item(group, controller);
		}
		else
		{
			Singleton<RealWeather>.p_instance.m_weatherControllers.Add(group, controller);
		}
		if (!Singleton<RealWeather>.p_instance.m_weatherControllersList.Contains(controller))
		{
			if (Singleton<RealWeather>.p_instance.m_weatherControllersList.Count > 0)
			{
				List<RealWeatherController> weatherControllersList = Singleton<RealWeather>.p_instance.m_weatherControllersList;
				weatherControllersList.get_Item(weatherControllersList.Count - 1).StackTop = false;
			}
			Singleton<RealWeather>.p_instance.m_weatherControllersList.Add(controller);
			controller.StackTop = true;
			Singleton<RealWeather>.p_instance.m_weatherController = controller;
		}
	}

	public static void UnRegister(RealWeatherController controller, EWeatherGroup group)
	{
		if (Singleton<RealWeather>.p_instance.m_weatherControllers.TryGetValue(group, out var value) && value == controller)
		{
			Singleton<RealWeather>.p_instance.m_weatherControllers.Remove(group);
		}
		if (Singleton<RealWeather>.p_instance.m_weatherControllersList.Contains(controller))
		{
			Singleton<RealWeather>.p_instance.m_weatherControllersList.Remove(controller);
			int num = Singleton<RealWeather>.p_instance.m_weatherControllersList.Count - 1;
			if (num >= 0)
			{
				Singleton<RealWeather>.p_instance.m_weatherControllersList.get_Item(num).StackTop = true;
				Singleton<RealWeather>.p_instance.m_weatherController = Singleton<RealWeather>.p_instance.m_weatherControllersList.get_Item(num);
				Singleton<RealWeather>.p_instance.m_weatherController.Tick(0f);
			}
			else
			{
				Singleton<RealWeather>.p_instance.m_weatherController = null;
			}
		}
	}

	public static void ForceFreshCurWeather()
	{
		if (IsWeatherActive)
		{
			Singleton<RealWeather>.p_instance.m_weatherController.Tick(0f);
		}
	}

	public static void SetTime(float timeOfDay)
	{
		if (IsWeatherActive)
		{
			float num = Mathf.Clamp(timeOfDay, 0f, 2400f);
			if (Singleton<RealWeather>.p_instance.m_weatherController.timeOfDay != num)
			{
				Singleton<RealWeather>.p_instance.m_weatherController.timeOfDay = num;
				Singleton<RealWeather>.p_instance.m_weatherController.timeOfDaySec = num * 36f;
				Singleton<RealWeather>.p_instance.m_weatherController.Tick(0f);
			}
		}
	}

	public static void SetTimeTick(float tick)
	{
		if (IsWeatherActive)
		{
			tick = Mathf.Clamp(tick, 0f, 120f);
			Singleton<RealWeather>.p_instance.m_weatherController.timeTick = tick;
			Singleton<RealWeather>.p_instance.m_weatherController.timeTickCoeff = tick * 36f;
		}
	}

	public static float GetTimeTick()
	{
		if (!IsWeatherActive)
		{
			return -1f;
		}
		return Singleton<RealWeather>.p_instance.m_weatherController.timeTick;
	}

	public static float GetTimeOfDay()
	{
		if (!IsWeatherActive)
		{
			return -1f;
		}
		return Singleton<RealWeather>.p_instance.m_weatherController.timeOfDay;
	}

	public static bool GetDayOrNight(out bool IsDayOrNight)
	{
		IsDayOrNight = false;
		if (!IsWeatherActive)
		{
			return false;
		}
		IsDayOrNight = Singleton<RealWeather>.p_instance.m_weatherController.time.GetDayOrNight();
		return true;
	}

	public static List<string> GetWeatherList()
	{
		if (!IsWeatherActive)
		{
			return null;
		}
		return Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames;
	}

	public static void SetWeather(int index)
	{
		if (!IsWeatherActive)
		{
			return;
		}
		if (index >= Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.Count || index < 0)
		{
			if (Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames != null && Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.Count > 0)
			{
				SetWeather(Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.get_Item(0));
			}
		}
		else
		{
			SetWeather(Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.get_Item(index));
		}
	}

	public static void SetWeather(string themeName, float fadeSpd = 0.05f)
	{
		if (IsWeatherActive)
		{
			Singleton<RealWeather>.p_instance.m_weatherController.SetWeather(themeName, fadeSpd);
		}
	}

	public static int GetCurWeather()
	{
		if (!IsWeatherActive)
		{
			return -1;
		}
		return Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.IndexOf(Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName);
	}

	public static string GetCurWeatherName()
	{
		if (!IsWeatherActive)
		{
			return null;
		}
		return Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName;
	}

	public static void SetWeatherByGroup(string weatherName, EWeatherGroup weatherGroup = EWeatherGroup.Scene, float fadeSpd = 0.05f)
	{
		RealWeatherController weatherControllerByGroup = GetWeatherControllerByGroup(weatherGroup);
		if (!(weatherControllerByGroup == null) && weatherControllerByGroup.HasTheme(weatherName))
		{
			weatherControllerByGroup.SetWeather(weatherName, fadeSpd);
		}
	}

	public static void SetUpdate(bool update)
	{
		if (IsWeatherActive)
		{
			Singleton<RealWeather>.p_instance.m_weatherController.canUpdate = update;
		}
	}

	public static float GetAnimTime()
	{
		if (!IsWeatherActive)
		{
			return -1f;
		}
		return Singleton<RealWeather>.p_instance.m_weatherController.AnimTime;
	}

	public static void ChangeWeather(int index, float timeOfDay, float tick)
	{
		if (IsWeatherActive && index < Singleton<RealWeather>.p_instance.m_weatherController.ThemeCount)
		{
			ChangeWeather(Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.get_Item(index), timeOfDay, tick);
		}
	}

	public static void ChangeWeather(string index, float timeOfDay, float tick)
	{
		if (IsWeatherActive)
		{
			tick = Mathf.Clamp(tick, 0f, 120f);
			float timeOfDay2 = Mathf.Clamp(timeOfDay, 0f, 2400f);
			if (Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName != index)
			{
				Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName = index;
			}
			Singleton<RealWeather>.p_instance.m_weatherController.timeTick = tick;
			if (tick <= 0f)
			{
				Singleton<RealWeather>.p_instance.m_weatherController.timeOfDay = timeOfDay2;
			}
		}
	}

	public static void ChangeWeatherVolume(int index)
	{
		if (IsWeatherActive && index < Singleton<RealWeather>.p_instance.m_weatherController.ThemeCount)
		{
			string text = Singleton<RealWeather>.p_instance.m_weatherController.AllThemeNames.get_Item(index);
			if (!(Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName == text))
			{
				Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName = text;
			}
		}
	}

	public static void ChangeWeatherVolume(string index)
	{
		if (IsWeatherActive && !(Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName == index))
		{
			Singleton<RealWeather>.p_instance.m_weatherController.curWeatherName = index;
		}
	}

	public static void ChangeTickVolume(float tick)
	{
		if (IsWeatherActive)
		{
			tick = Mathf.Clamp(tick, 0f, 120f);
			Singleton<RealWeather>.p_instance.m_weatherController.timeTick = tick;
		}
	}

	public static void ChangeTimeVolume(float timeOfDay)
	{
		if (IsWeatherActive)
		{
			float timeOfDay2 = Mathf.Clamp(timeOfDay, 0f, 2400f);
			Singleton<RealWeather>.p_instance.m_weatherController.timeOfDay = timeOfDay2;
		}
	}

	public static WeatherBaseModule GetWeatherModuleByGroup<T>(EWeatherGroup group) where T : WeatherBaseModule
	{
		return GetWeatherControllerByGroup(group)?.GetWeatherModule<T>();
	}

	public static WeatherWind GetWeatherWind()
	{
		return GetWeatherModuleByGroup<WeatherWind>(EWeatherGroup.Scene) as WeatherWind;
	}

	[Obsolete("cameraType已经不再用了")]
	public static void ChangeCameraTriggerType(CameraType cameraType)
	{
	}

	public static void ChangeCameraTiggerFadeSpd(float spd)
	{
		if (Singleton<RealWeather>.p_instance != null && (bool)Singleton<RealWeather>.p_instance.m_weatherController)
		{
			Singleton<RealWeather>.p_instance.m_weatherController.cameraTriggerFadeSpd = Mathf.Clamp(spd, 0.01f, 1f);
		}
	}

	public static void SetPower(float rate)
	{
		WeatherWind weatherWind = GetWeatherModuleByGroup<WeatherWind>(EWeatherGroup.Scene) as WeatherWind;
		if (weatherWind != null)
		{
			weatherWind.SetPower(rate);
		}
		WeatherMotionElement weatherMotionElement = GetWeatherModuleByGroup<WeatherMotionElement>(EWeatherGroup.Scene) as WeatherMotionElement;
		if (weatherMotionElement != null)
		{
			weatherMotionElement.m_setting.elementIntensityMaster = rate;
		}
	}

	public static void StorySetUpdateBatch(bool state)
	{
		SetUpdateBatchEnable(state, ERealWeatherModType.Story);
	}

	public static void UISetUpdateBatchEnable()
	{
		SetUpdateBatchEnable(state: true, ERealWeatherModType.UIChangeTime);
	}

	public static void UISetUpdateBatchDisable()
	{
		SetUpdateBatchEnable(state: false, ERealWeatherModType.UIChangeTime);
	}

	public static void SetUpdateBatchEnable(bool state, ERealWeatherModType modType)
	{
		bool flag = forbiddenModUpdateFlag > 0;
		if (!state)
		{
			forbiddenModUpdateFlag |= 1 << (int)modType;
		}
		else
		{
			forbiddenModUpdateFlag &= ~(1 << (int)modType);
		}
		bool flag2 = forbiddenModUpdateFlag > 0;
		if (flag != flag2)
		{
			RefreshUpdateBatch();
		}
	}

	public static void RefreshUpdateBatch()
	{
		RealWeatherController realWeatherController = Singleton<RealWeather>.p_instance?.m_weatherController;
		if (!(realWeatherController == null))
		{
			if (forbiddenModUpdateFlag > 0)
			{
				realWeatherController.SetBatchOverride(1);
			}
			else
			{
				realWeatherController.ClearBatchOverride();
			}
			realWeatherController.ResetFullUpdateCount();
			realWeatherController.Tick(0f);
		}
	}

	public static void MarkWeatherDirty()
	{
		Singleton<RealWeather>.p_instance?.m_weatherController?.ResetFullUpdateCount();
	}
}
