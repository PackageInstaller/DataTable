using System;

namespace Azur.Gameplay.Standby;

public class StandbyScreenDimmer : IDisposable
{
	private ScreenBrightnessController m_Controller;

	private bool m_IsDimmed;

	public void Initialize()
	{
		m_Controller = new ScreenBrightnessController();
		m_Controller.Initialize();
	}

	public void DimScreen(float darkness)
	{
		if (!m_IsDimmed)
		{
			m_IsDimmed = true;
			float brightness = 1f - darkness;
			m_Controller?.SetBrightness(brightness);
		}
	}

	public void RestoreBrightness()
	{
		if (m_IsDimmed)
		{
			m_IsDimmed = false;
			m_Controller?.RestoreBrightness();
		}
	}

	public void ForceRestore()
	{
		if (m_IsDimmed)
		{
			m_IsDimmed = false;
			m_Controller?.RestoreBrightness();
		}
	}

	public void Dispose()
	{
		m_Controller?.Dispose();
		m_Controller = null;
	}
}
