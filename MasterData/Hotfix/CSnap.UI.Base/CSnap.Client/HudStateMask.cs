using System.Collections.Generic;

namespace CSnap.Client;

public class HudStateMask
{
	private uint m_LastMask;

	private uint _m_Mask;

	public Dictionary<HudState, IHudStateMonitor> hudStateMonitorDic = new Dictionary<HudState, IHudStateMonitor>
	{
		{
			HudState.ShowMiniMap,
			new MinimapStateMonitor()
		},
		{
			HudState.PlayerDead,
			new PlayerStateMonitor()
		},
		{
			HudState.GameResultHideUI,
			new GameResultHideUIMonitor()
		},
		{
			HudState.PlotHideUI,
			new PlotHideUiMonitor()
		},
		{
			HudState.TimelineHideUI,
			new TimelineHideUiMonitor()
		}
	};

	private uint m_Mask
	{
		get
		{
			return _m_Mask;
		}
		set
		{
			if (_m_Mask != value)
			{
				_m_Mask = value;
			}
		}
	}

	public bool IsShowMiniMap
	{
		get
		{
			return GetHudState(HudState.ShowMiniMap);
		}
		set
		{
			SetHudState(HudState.ShowMiniMap, value);
		}
	}

	public bool IsPlayerDead
	{
		get
		{
			return GetHudState(HudState.PlayerDead);
		}
		set
		{
			SetHudState(HudState.PlayerDead, value);
		}
	}

	public bool IsGameResultHideUI
	{
		get
		{
			return GetHudState(HudState.GameResultHideUI);
		}
		set
		{
			SetHudState(HudState.GameResultHideUI, value);
		}
	}

	public bool IsPlotHideUI
	{
		get
		{
			return GetHudState(HudState.PlotHideUI);
		}
		set
		{
			SetHudState(HudState.PlotHideUI, value);
		}
	}

	public bool IsTimelineHideUI
	{
		get
		{
			return GetHudState(HudState.TimelineHideUI);
		}
		set
		{
			SetHudState(HudState.TimelineHideUI, value);
		}
	}

	public event HudStateChanged HudStateChangeCallBack;

	public HudStateMask()
	{
		m_Mask = 0u;
	}

	public void CompareToStorageSample()
	{
		uint num = m_LastMask ^ m_Mask;
		m_LastMask = m_Mask;
		if (num != 0)
		{
			HudStateChangeCallBack?.Invoke(num);
		}
	}

	public void Reset()
	{
		m_Mask = 0u;
	}

	public bool GetAnyHudState(HudState state)
	{
		return (m_Mask & (uint)state) != 0;
	}

	public bool GetHudState(HudState state)
	{
		return (m_Mask & (uint)state) == (uint)state;
	}

	public void SetHudState(HudState state, bool value)
	{
		if (value)
		{
			SetHudStateMask((uint)state);
		}
		else
		{
			ClearHudStateMask((uint)state);
		}
	}

	private void SetHudStateMask(uint mask)
	{
		m_Mask |= mask;
	}

	private void ClearHudStateMask(uint mask)
	{
		m_Mask &= ~mask;
	}
}
