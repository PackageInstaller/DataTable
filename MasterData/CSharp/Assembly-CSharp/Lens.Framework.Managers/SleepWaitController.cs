using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Framework.Managers;

public class SleepWaitController : BaseFrameRateController
{
	private WaitForEndOfFrame m_WaitForEndOfFrame;

	private Coroutine m_Coroutine;

	private Stopwatch m_Stopwatch;

	private long m_LastFrameTicks;

	private long m_DesiredFrameTicks;

	private long m_NextFrameDeadlineTicks;

	private long m_MinFrameIntervalTicks;

	private long m_MaxBehindTicks;

	public static double m_SleepGuardMs = 1.5;

	public static double m_FinalYieldThresholdMs = 0.8;

	private double m_MinFrameIntervalRatio = 0.97;

	public static int s_UnityTargetFrameRate = 60;

	public SleepWaitController()
	{
		m_WaitForEndOfFrame = new WaitForEndOfFrame();
		m_Stopwatch = new Stopwatch();
	}

	protected override void OnEnable()
	{
		StartCoroutine();
		m_Stopwatch.Restart();
		m_LastFrameTicks = 0L;
		RefreshTimingParams(resetDeadline: true);
	}

	protected override void OnDisable()
	{
		ClearCoroutine();
		m_Stopwatch.Stop();
		m_NextFrameDeadlineTicks = 0L;
	}

	protected override void OnTargetFrameRateChange()
	{
		Application.targetFrameRate = GetTargetFrame();
		RefreshTimingParams(resetDeadline: true);
	}

	private void StartCoroutine()
	{
		ClearCoroutine();
		m_Coroutine = SingletonMono<FrameRateManager>.Instance.StartCoroutine(MainLoopCoroutine());
	}

	private void ClearCoroutine()
	{
		if (m_Coroutine != null)
		{
			SingletonMono<FrameRateManager>.Instance.StopCoroutine(m_Coroutine);
			m_Coroutine = null;
		}
	}

	private IEnumerator MainLoopCoroutine()
	{
		while (true)
		{
			yield return m_WaitForEndOfFrame;
			if (TargetFrameRate > 0)
			{
				WaitForNextFrame();
			}
		}
	}

	private void WaitForNextFrame()
	{
		if (!m_Stopwatch.IsRunning || m_DesiredFrameTicks <= 0)
		{
			return;
		}
		if (m_NextFrameDeadlineTicks <= 0)
		{
			m_NextFrameDeadlineTicks = m_Stopwatch.ElapsedTicks + m_DesiredFrameTicks;
		}
		long elapsedTicks = m_Stopwatch.ElapsedTicks;
		long num = m_NextFrameDeadlineTicks - elapsedTicks;
		if (num > 0)
		{
			double num2 = (double)num * 1000.0 / (double)Stopwatch.Frequency;
			if (num2 > m_SleepGuardMs)
			{
				Thread.Sleep(Mathf.Max(1, Mathf.FloorToInt((float)(num2 - m_SleepGuardMs))));
			}
			elapsedTicks = m_Stopwatch.ElapsedTicks;
			num = m_NextFrameDeadlineTicks - elapsedTicks;
			if (num > 0 && (double)num * 1000.0 / (double)Stopwatch.Frequency > m_FinalYieldThresholdMs)
			{
				Thread.Sleep(0);
			}
		}
		long elapsedTicks2 = m_Stopwatch.ElapsedTicks;
		long val = m_NextFrameDeadlineTicks + m_DesiredFrameTicks;
		long val2 = elapsedTicks2 + m_MinFrameIntervalTicks;
		m_NextFrameDeadlineTicks = Math.Max(val, val2);
	}

	private void RefreshTimingParams(bool resetDeadline)
	{
		if (TargetFrameRate <= 0 || TargetFrameTime <= 0.0)
		{
			m_DesiredFrameTicks = 0L;
			m_MinFrameIntervalTicks = 0L;
			if (resetDeadline)
			{
				m_NextFrameDeadlineTicks = 0L;
			}
			return;
		}
		m_DesiredFrameTicks = (long)(TargetFrameTime * (double)Stopwatch.Frequency);
		m_DesiredFrameTicks = Math.Max(1L, m_DesiredFrameTicks);
		m_MinFrameIntervalTicks = (long)((double)m_DesiredFrameTicks * m_MinFrameIntervalRatio);
		m_MinFrameIntervalTicks = Math.Max(1L, m_MinFrameIntervalTicks);
		if (resetDeadline)
		{
			long num = (m_Stopwatch.IsRunning ? m_Stopwatch.ElapsedTicks : 0);
			m_NextFrameDeadlineTicks = num + m_DesiredFrameTicks;
		}
	}

	private int GetTargetFrame()
	{
		if (TargetFrameRate < 0 || TargetFrameRate > 60)
		{
			return TargetFrameRate;
		}
		if (TargetFrameRate <= 30)
		{
			return 30;
		}
		return 60;
	}
}
