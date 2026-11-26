using System;
using UnityEngine;

namespace Azur.Gameplay.Standby;

public class ScreenBrightnessController : IDisposable
{
	private float m_SavedBrightness = -1f;

	private bool m_HasSavedBrightness;

	public void Initialize()
	{
		InitializePlatform();
	}

	public void SetBrightness(float brightness)
	{
		if (float.IsNaN(brightness))
		{
			Debug.LogError("[ScreenBrightness] 亮度值不能为 NaN");
			return;
		}
		SaveCurrentBrightnessIfNeeded();
		brightness = ((brightness < 0f) ? (-1f) : Mathf.Clamp01(brightness));
		TrySetBrightness(brightness);
	}

	public void RestoreBrightness()
	{
		if (m_HasSavedBrightness && TrySetBrightness(m_SavedBrightness))
		{
			m_HasSavedBrightness = false;
		}
	}

	private void SaveCurrentBrightnessIfNeeded()
	{
		if (!m_HasSavedBrightness && TryCaptureBrightness(out var brightness))
		{
			m_SavedBrightness = brightness;
			m_HasSavedBrightness = true;
		}
	}

	public void Dispose()
	{
		if (m_HasSavedBrightness)
		{
			RestoreBrightness();
		}
		DisposePlatform();
	}

	private void InitializePlatform()
	{
	}

	private bool TryGetBrightness(out float brightness)
	{
		brightness = 1f;
		return true;
	}

	private bool TryCaptureBrightness(out float brightness)
	{
		brightness = 1f;
		return false;
	}

	private bool TrySetBrightness(float brightness)
	{
		return true;
	}

	private void DisposePlatform()
	{
	}
}
