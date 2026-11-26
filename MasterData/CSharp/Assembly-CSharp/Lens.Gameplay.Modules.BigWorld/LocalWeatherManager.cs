using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class LocalWeatherManager : BasePlay
{
	private List<LocalWeatherTrigger> m_stayingTriggers = new List<LocalWeatherTrigger>();

	private string m_originWeather;

	private string m_mainWeatherName;

	private string m_secondWeatherName;

	private Dictionary<string, float> m_weatherWeights = new Dictionary<string, float>();

	private Dictionary<string, float> m_realWeatherWeights = new Dictionary<string, float>();

	private RealWeatherController m_weatherController;

	private bool m_isTransmitting;

	private int m_transmitStartFrame = -1;

	private bool m_hasTransmitVolumeSample;

	private string m_transmitVolumeTheme;

	private int m_transmitOverFrame = -1;

	private bool isFristFrame = true;

	private AzurPlayCommonDegradeItem m_degradeItem;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		isFristFrame = true;
		m_weatherController = null;
		m_isTransmitting = false;
		m_transmitStartFrame = -1;
		m_hasTransmitVolumeSample = false;
		m_transmitVolumeTheme = null;
		m_transmitOverFrame = -1;
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
		m_stayingTriggers.Clear();
		m_originWeather = null;
		m_mainWeatherName = null;
		m_secondWeatherName = null;
		m_weatherWeights.Clear();
		m_realWeatherWeights.Clear();
		m_weatherController = null;
		m_isTransmitting = false;
		m_transmitStartFrame = -1;
		m_hasTransmitVolumeSample = false;
		m_transmitVolumeTheme = null;
		m_transmitOverFrame = -1;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			if (m_transmitStartFrame >= 0 && Time.frameCount <= m_transmitStartFrame + 1 && m_mainWeatherName != null)
			{
				m_isTransmitting = true;
			}
			UpdateLerp(deltaTime);
			ApplyWeatherImmediatelyAfterTransmit();
		}
	}

	private void UpdateLerp(float deltaTime, bool checkOtherChanged = true, bool immediately = false)
	{
		if (!Singleton<RealWeather>.isInstanced)
		{
			return;
		}
		RealWeatherController realWeatherController = m_weatherController;
		if (realWeatherController == null)
		{
			if (m_mainWeatherName == null)
			{
				return;
			}
			realWeatherController = RealWeather.getCurrentWeatherController();
			if (realWeatherController == null || !realWeatherController.HasTheme(m_mainWeatherName))
			{
				return;
			}
			m_weatherController = realWeatherController;
			if (m_originWeather == null)
			{
				m_originWeather = realWeatherController.curWeatherName;
			}
		}
		bool flag = isFristFrame | immediately;
		if (isFristFrame)
		{
			isFristFrame = false;
		}
		realWeatherController.autoUpdate = m_mainWeatherName == null;
		if (realWeatherController.autoUpdate)
		{
			return;
		}
		string curWeatherName = realWeatherController.curWeatherName;
		if (checkOtherChanged && curWeatherName != null && curWeatherName != m_mainWeatherName)
		{
			m_originWeather = curWeatherName;
			OnTriggerChanged(recordBeforeChange: false);
		}
		if (m_mainWeatherName == null)
		{
			return;
		}
		UpdateWeights();
		m_weatherWeights.TryGetValue(m_mainWeatherName, out var value);
		float num = Mathf.Max(1f, value);
		float num2 = value / num;
		if (m_realWeatherWeights.TryGetValue(m_mainWeatherName, out var value2))
		{
			float num3 = realWeatherController.cameraTriggerFadeSpd * 10f * deltaTime;
			if (flag)
			{
				num3 = 1f;
			}
			num2 = ((num2 < value2) ? Mathf.Max(value2 - num3, num2) : Mathf.Min(value2 + num3, num2));
			m_realWeatherWeights.set_Item(m_mainWeatherName, num2);
			if (realWeatherController.lastWeatherName != null)
			{
				m_realWeatherWeights.set_Item(realWeatherController.lastWeatherName, 1f - num2);
			}
		}
		realWeatherController.lerpPercent = num2;
	}

	private void OnTransmitStart(EWorldEvent id, VarList args)
	{
		m_isTransmitting = false;
		m_transmitStartFrame = Time.frameCount;
		m_hasTransmitVolumeSample = false;
		m_transmitVolumeTheme = null;
		m_transmitOverFrame = -1;
	}

	private void OnTransmitOver(EWorldEvent id, VarList args)
	{
		if (m_isTransmitting)
		{
			m_transmitOverFrame = Time.frameCount;
		}
		m_isTransmitting = false;
		m_transmitStartFrame = -1;
	}

	private void ApplyWeatherImmediatelyAfterTransmit()
	{
		if (m_transmitOverFrame < 0 || Time.frameCount <= m_transmitOverFrame)
		{
			return;
		}
		if (m_weatherController == null)
		{
			m_weatherController = RealWeather.getCurrentWeatherController();
		}
		if (m_weatherController == null || !m_weatherController.Active)
		{
			return;
		}
		if (m_mainWeatherName == null)
		{
			WeatherTrigger component = VolumeManager.instance.stack.GetComponent<WeatherTrigger>();
			string text = (((bool)component && component.weatherTheme.overrideState) ? component.lastTheme : null);
			if (!m_hasTransmitVolumeSample || m_transmitVolumeTheme != text)
			{
				m_hasTransmitVolumeSample = true;
				m_transmitVolumeTheme = text;
				return;
			}
		}
		m_transmitOverFrame = -1;
		m_hasTransmitVolumeSample = false;
		m_transmitVolumeTheme = null;
		if (m_mainWeatherName != null)
		{
			UpdateLerp(0f, checkOtherChanged: true, immediately: true);
			RefreshWeather();
		}
		else
		{
			m_weatherController.ApplyVolumeWeatherImmediately();
		}
	}

	public void OnTriggerEnter(LocalWeatherTrigger localWeatherTrigger)
	{
		if (Singleton<RealWeather>.isInstanced && m_stayingTriggers.Count <= 0)
		{
			RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
			m_weatherController = ((currentWeatherController != null && currentWeatherController.HasTheme(localWeatherTrigger.weatherTheme)) ? currentWeatherController : null);
			m_originWeather = m_weatherController?.curWeatherName;
		}
		if (!m_stayingTriggers.Contains(localWeatherTrigger))
		{
			m_stayingTriggers.Add(localWeatherTrigger);
			OnTriggerChanged();
		}
		UpdateLerp(0f);
		RefreshWeather();
	}

	public void OnTriggerExit(LocalWeatherTrigger localWeatherTrigger)
	{
		if (m_stayingTriggers.Contains(localWeatherTrigger))
		{
			m_stayingTriggers.Remove(localWeatherTrigger);
			OnTriggerChanged();
		}
	}

	private void OnTriggerChanged(bool recordBeforeChange = true)
	{
		UpdateTriggers();
		if (!Singleton<RealWeather>.isInstanced)
		{
			return;
		}
		if (m_weatherController == null && m_mainWeatherName != null)
		{
			RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
			if (currentWeatherController != null && currentWeatherController.HasTheme(m_mainWeatherName))
			{
				m_weatherController = currentWeatherController;
				if (m_originWeather == null)
				{
					m_originWeather = currentWeatherController.curWeatherName;
				}
			}
		}
		if (m_mainWeatherName != null)
		{
			if (recordBeforeChange)
			{
				RecordWeatherWeights();
			}
			ChangeWeather(m_mainWeatherName);
			RealWeatherController weatherController = m_weatherController;
			if (weatherController != null)
			{
				weatherController.autoUpdate = false;
				weatherController.lastWeatherName = m_secondWeatherName;
				UpdateLerp(0f, recordBeforeChange);
				RefreshWeather();
			}
		}
		else if (m_originWeather != null)
		{
			ChangeWeather(m_originWeather);
			RealWeatherController weatherController2 = m_weatherController;
			if (weatherController2 != null)
			{
				weatherController2.autoUpdate = true;
				weatherController2.lastWeatherName = null;
				RefreshWeather();
			}
		}
		else
		{
			RealWeatherController weatherController3 = m_weatherController;
			if (weatherController3 != null)
			{
				weatherController3.autoUpdate = true;
				weatherController3.lastWeatherName = null;
				RefreshWeather();
			}
		}
	}

	private void UpdateTriggers()
	{
		m_mainWeatherName = null;
		m_secondWeatherName = null;
		if (m_stayingTriggers.Count <= 0)
		{
			return;
		}
		int num = int.MinValue;
		int num2 = int.MinValue;
		string text = null;
		string text2 = null;
		for (int num3 = m_stayingTriggers.Count - 1; num3 >= 0; num3--)
		{
			LocalWeatherTrigger localWeatherTrigger = m_stayingTriggers.get_Item(num3);
			if (localWeatherTrigger == null)
			{
				m_stayingTriggers.RemoveAt(num3);
			}
			else if (!string.IsNullOrEmpty(localWeatherTrigger.weatherTheme))
			{
				if (num < localWeatherTrigger.priority)
				{
					if (text != localWeatherTrigger.weatherTheme)
					{
						num2 = num;
						text2 = text;
					}
					num = localWeatherTrigger.priority;
					text = localWeatherTrigger.weatherTheme;
				}
				else if (num2 < localWeatherTrigger.priority && text != localWeatherTrigger.weatherTheme)
				{
					num2 = localWeatherTrigger.priority;
					text2 = localWeatherTrigger.weatherTheme;
				}
			}
		}
		m_mainWeatherName = text;
		m_secondWeatherName = text2 ?? m_originWeather;
	}

	private void UpdateWeights()
	{
		m_weatherWeights.Clear();
		if (m_mainWeatherName == null)
		{
			return;
		}
		m_weatherWeights.Add(m_mainWeatherName, 0f);
		if (m_secondWeatherName != null && m_secondWeatherName != m_mainWeatherName)
		{
			m_weatherWeights.Add(m_secondWeatherName, 0f);
		}
		foreach (LocalWeatherTrigger stayingTrigger in m_stayingTriggers)
		{
			if (m_weatherWeights.TryGetValue(stayingTrigger.weatherTheme, out var value))
			{
				m_weatherWeights.set_Item(stayingTrigger.weatherTheme, value + stayingTrigger.lerpPercent);
			}
		}
	}

	private void RecordWeatherWeights()
	{
		RealWeatherController weatherController = m_weatherController;
		if (!(weatherController == null))
		{
			m_realWeatherWeights.Clear();
			if (weatherController.curWeatherName != null)
			{
				m_realWeatherWeights.set_Item(weatherController.curWeatherName, weatherController.lerpPercent);
			}
			if (weatherController.lastWeatherName != null)
			{
				m_realWeatherWeights.set_Item(weatherController.lastWeatherName, 1f - weatherController.lerpPercent);
			}
		}
	}

	private void ChangeWeather(string targetWeather)
	{
		_ = m_weatherController?.curWeatherName;
		m_weatherController?.SetWeather(targetWeather);
	}

	private void RefreshWeather()
	{
		if (!(m_weatherController == null))
		{
			m_weatherController.ResetFullUpdateCount();
			if (m_weatherController.Active)
			{
				m_weatherController.Tick(0f);
			}
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("LocalWeatherManager.OnUpdate", Macro.EWorldDegradeSlot.LocalWeatherManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
