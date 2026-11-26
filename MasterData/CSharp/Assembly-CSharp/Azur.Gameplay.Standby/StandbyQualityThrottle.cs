using Lens.Gameplay.Setting;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Standby;

public class StandbyQualityThrottle
{
	private const int LIGHT_STANDBY_FPS = 30;

	private const int DEEP_STANDBY_FPS = 5;

	private bool m_LightThrottled;

	private bool m_DeepThrottled;

	private int m_SavedFrameRate;

	private bool m_FrameRateSaved;

	public void ApplyLightStandby()
	{
		if (!m_LightThrottled)
		{
			SaveFrameRate();
			AzurQualityIDs.Azur.OverrideValue("TargetFrameRate", 30);
			m_LightThrottled = true;
		}
	}

	public void ApplyDeepStandby()
	{
		if (!m_DeepThrottled)
		{
			SaveFrameRate();
			GameSettingUtil.SetLowestQuality();
			AzurQualityIDs.Azur.OverrideValue("TargetFrameRate", 5);
			m_LightThrottled = false;
			m_DeepThrottled = true;
		}
	}

	public void Restore()
	{
		RestoreFrameRate();
		if (m_DeepThrottled)
		{
			GameSettingUtil.RevertLastQuality();
		}
		m_LightThrottled = false;
		m_DeepThrottled = false;
	}

	private void SaveFrameRate()
	{
		if (!m_FrameRateSaved)
		{
			m_SavedFrameRate = AzurQualityIDs.Azur.Data.FrameRate;
			m_FrameRateSaved = true;
		}
	}

	private void RestoreFrameRate()
	{
		if (m_FrameRateSaved)
		{
			AzurQualityIDs.Azur.OverrideValue("TargetFrameRate", m_SavedFrameRate);
			m_FrameRateSaved = false;
		}
	}
}
