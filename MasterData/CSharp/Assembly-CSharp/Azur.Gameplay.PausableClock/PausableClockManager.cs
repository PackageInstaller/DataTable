using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PausableClock;

public class PausableClockManager : BasePlay<PausableClockEvent>
{
	private struct ClockEntry
	{
		public long nowMS;

		public long baselineMS;

		public bool paused;

		public long totalPausedMS;

		public long localPausedBaselineMS;
	}

	private Dictionary<string, ClockEntry> m_Clocks;

	private int m_SyncSeq;

	private long m_LastWarnMS;

	public int clockCount
	{
		get
		{
			if (m_Clocks != null)
			{
				return m_Clocks.Count;
			}
			return 0;
		}
	}

	public int syncSeq => m_SyncSeq;

	public bool isDungeonPaused => IsPaused("campaign");

	public long dungeonNowMS
	{
		get
		{
			if (TryGetDungeonNowMS(out var nowMS))
			{
				return nowMS;
			}
			WarnDungeonClockNotHooked();
			return 0L;
		}
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		m_Clocks = new Dictionary<string, ClockEntry>();
		m_SyncSeq = 0;
		m_LastWarnMS = 0L;
		NetManager.AddListener<SCPausableClockSync>(CSProtoIDType.SCProtoPausableClockSync, OnClockSync);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		NetManager.RemoveListener<SCPausableClockSync>(CSProtoIDType.SCProtoPausableClockSync, OnClockSync);
		m_Clocks.Clear();
	}

	public bool TryGetNowMS(string name, out long nowMS)
	{
		nowMS = 0L;
		if (string.IsNullOrEmpty(name) || !m_Clocks.TryGetValue(name, out var value))
		{
			return false;
		}
		nowMS = Advance(value);
		return true;
	}

	public bool IsPaused(string name)
	{
		if (string.IsNullOrEmpty(name) || !m_Clocks.TryGetValue(name, out var value))
		{
			return false;
		}
		return value.paused;
	}

	public bool TryGetTotalPausedMS(string name, out long totalPausedMS)
	{
		totalPausedMS = 0L;
		if (string.IsNullOrEmpty(name) || !m_Clocks.TryGetValue(name, out var value))
		{
			return false;
		}
		totalPausedMS = value.totalPausedMS;
		return true;
	}

	public bool TryGetDungeonNowMS(out long nowMS)
	{
		return TryGetNowMS("campaign", out nowMS);
	}

	private void WarnDungeonClockNotHooked()
	{
		long num = (long)TimeUtility.NowMillisecond;
		if (num - m_LastWarnMS >= 5000)
		{
			m_LastWarnMS = num;
			MJLog.LogError("[PausableClock] 副本时钟{0}未接入, 倒计时已卡死! 时钟条数:{1} 同步次数:{2}", "campaign", clockCount, m_SyncSeq, ELogModule.GameTime);
		}
	}

	private long Advance(ClockEntry entry)
	{
		if (entry.paused)
		{
			return entry.nowMS;
		}
		long num = (long)TimeUtility.NowServerCorrectableMS - entry.baselineMS;
		if (num < 0)
		{
			num = 0L;
		}
		long num2 = GetLocalPauseAccumulatedMS() - entry.localPausedBaselineMS;
		if (num2 > 0 && IsLocalPausing())
		{
			num -= num2;
		}
		if (num < 0)
		{
			num = 0L;
		}
		return entry.nowMS + num;
	}

	private static long GetLocalPauseAccumulatedMS()
	{
		return AzurWorld.WorldElapseMgr?.GetPauseAccumulatedMS() ?? 0;
	}

	private static bool IsLocalPausing()
	{
		return AzurWorld.WorldElapseMgr?.IsPauseState() ?? false;
	}

	private void OnClockSync(int code, SCPausableClockSync rsp)
	{
		if (code == 0 && rsp != null && !string.IsNullOrEmpty(rsp.name))
		{
			bool flag = rsp.name == "campaign";
			long syncTimeMs = (long)rsp.syncTimeMs;
			m_Clocks.set_Item(rsp.name, new ClockEntry
			{
				nowMS = rsp.nowMs,
				baselineMS = syncTimeMs,
				paused = rsp.paused,
				totalPausedMS = rsp.totalPausedMs,
				localPausedBaselineMS = GetLocalPauseAccumulatedMS()
			});
			if (flag)
			{
				CheckPauseAccount(rsp);
			}
			m_SyncSeq++;
			Dispatch(PausableClockEvent.ClockSync, VarList.Get() < m_SyncSeq);
		}
	}

	private void CheckPauseAccount(SCPausableClockSync clock)
	{
		WorldElapseManager worldElapseMgr = AzurWorld.WorldElapseMgr;
		if (worldElapseMgr != null)
		{
			long pauseAccumulatedMS = worldElapseMgr.GetPauseAccumulatedMS();
			long num = clock.totalPausedMs - pauseAccumulatedMS;
			if (num <= 2000)
			{
				_ = -2000;
			}
		}
	}
}
