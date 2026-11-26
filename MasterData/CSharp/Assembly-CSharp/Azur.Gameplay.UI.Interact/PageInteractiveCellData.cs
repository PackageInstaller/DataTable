using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.UI.Interact;

public sealed class PageInteractiveCellData
{
	private double m_LastClickMonotonicTime;

	public float lastClickcd { get; private set; }

	public bool isCellPressing { get; private set; }

	public void SetCellPressing(bool isPressing)
	{
		isCellPressing = isPressing;
	}

	public void SetInteractiveCD(int sec)
	{
		if (sec > 0)
		{
			lastClickcd = (float)sec * 0.001f;
			m_LastClickMonotonicTime = TimeUtility.MonotonicNowSeconds;
		}
	}

	public bool IsInInteractiveCD()
	{
		double num = TimeUtility.MonotonicNowSeconds - m_LastClickMonotonicTime;
		if (lastClickcd > 0f && num >= 0.0)
		{
			return num <= (double)lastClickcd;
		}
		return false;
	}

	public void ClearInteractiveCD()
	{
		lastClickcd = 0f;
		m_LastClickMonotonicTime = 0.0;
	}
}
