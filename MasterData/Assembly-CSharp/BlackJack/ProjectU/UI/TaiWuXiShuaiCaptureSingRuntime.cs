using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiCaptureSingRuntime
{
	private sealed class SingSchedule
	{
		public float Pitch;

		public float Size;

		public readonly HashSet<int> ForcedLoudSegments = new HashSet<int>();

		public readonly List<SingPulse> Pulses = new List<SingPulse>();
	}

	private sealed class SingPulse
	{
		public int Index;

		public int SegmentIndex;

		public float StartTime;

		public float EndTime;

		public int Level;
	}

	private const int LoudLevel = 80;

	private const int MaxPulsePerSegment = 12;

	private const float LoudDurationAdd = 0.67f;

	private const float SegmentGapMin = 0.6f;

	private const float SegmentGapMax = 1.8f;

	private const double DirectChangeProbability = 0.1;

	private const double PreferredChangeProbability = 0.8;

	private int m_nextPulseIndex;

	private readonly ConfigDataTaiWuXiShuaiCaptureSingInfo m_config;

	private readonly Dictionary<int, SingSchedule> m_schedules = new Dictionary<int, SingSchedule>();

	public TaiWuXiShuaiCaptureSingRuntime(TaiWuXiShuaiCaptureSessionInfo p1, ConfigDataTaiWuXiShuaiCaptureSingInfo p2)
	{
		m_config = p2;
		if (p1 != null && p1.GridInfos != null)
		{
			System.Random p3 = new System.Random((int)(p1.SessionId ^ (p1.SessionId >> 32)));
			List<TaiWuXiShuaiCaptureGridInfo> list = new List<TaiWuXiShuaiCaptureGridInfo>(p1.GridInfos);
			Shuffle(p3, list);
			List<TaiWuXiShuaiCaptureGridInfo> list2 = list.FindAll((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo2) => taiWuXiShuaiCaptureGridInfo2 != null && !taiWuXiShuaiCaptureGridInfo2.IsKingGrid);
			Shuffle(p3, list2);
			int num = Mathf.Min(list2.Count, NextInclusive(p3, p2?.SilentCountMin ?? 2, p2?.SilentCountMax ?? 3));
			HashSet<int> silentGridIndexes = new HashSet<int>();
			for (int num2 = 0; num2 < num; num2++)
			{
				silentGridIndexes.Add(list2.get_Item(num2).GridIndex);
			}
			List<TaiWuXiShuaiCaptureGridInfo> list3 = list.FindAll((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo2) => taiWuXiShuaiCaptureGridInfo2 != null && !silentGridIndexes.Contains(taiWuXiShuaiCaptureGridInfo2.GridIndex));
			Shuffle(p3, list3);
			int num3 = Mathf.Min(list3.Count, NextInclusive(p3, p2?.EarlySingerMin ?? 3, p2?.EarlySingerMax ?? 6));
			for (int num4 = 0; num4 < list3.Count; num4++)
			{
				TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo = list3.get_Item(num4);
				int p4 = ((num4 >= num3) ? (p2?.LateStartTimeMinMs ?? 15000) : 0);
				int p5 = ((num4 < num3) ? (p2?.EarlyStartTimeMaxMs ?? 7500) : (p2?.LateStartTimeMaxMs ?? 30000));
				float p6 = (float)NextInclusive(p3, p4, p5) / 1000f;
				m_schedules.set_Item(taiWuXiShuaiCaptureGridInfo.GridIndex, BuildSchedule(p3, taiWuXiShuaiCaptureGridInfo, p6));
			}
		}
	}

	public bool GetState(TaiWuXiShuaiCaptureGridInfo p1, float p2, float p3, out int p4, out float p5, out float p6, out float p7, out int p8)
	{
		p4 = 0;
		p5 = 1f;
		p6 = 0f;
		p7 = 0f;
		p8 = -1;
		if (p1 == null || !m_schedules.TryGetValue(p1.GridIndex, out var value))
		{
			return false;
		}
		float num = (float)((m_config == null) ? 80 : m_config.ForceLoudProgress) / 100f;
		int num2 = ((m_config == null) ? 80 : m_config.LoudLevel);
		for (int i = 0; i < value.Pulses.Count; i++)
		{
			SingPulse singPulse = value.Pulses.get_Item(i);
			if (!(p2 < singPulse.StartTime) && !(p2 >= singPulse.EndTime))
			{
				if (p3 >= num && value.ForcedLoudSegments.Add(singPulse.SegmentIndex) && singPulse.Level < num2)
				{
					EnterForcedLoudState(value, i, p2, num2);
				}
				p4 = singPulse.Level;
				p5 = value.Pitch;
				p6 = value.Size;
				p7 = singPulse.EndTime - singPulse.StartTime;
				p8 = singPulse.Index;
				return true;
			}
		}
		return false;
	}

	private void EnterForcedLoudState(SingSchedule p1, int p2, float p3, int p4)
	{
		SingPulse singPulse = p1.Pulses.get_Item(p2);
		float num = singPulse.EndTime - singPulse.StartTime + 0.67f;
		float num2 = p3 + num - singPulse.EndTime;
		singPulse.Index = m_nextPulseIndex++;
		singPulse.StartTime = p3;
		singPulse.EndTime = p3 + num;
		singPulse.Level = p4;
		for (int i = p2 + 1; i < p1.Pulses.Count; i++)
		{
			p1.Pulses.get_Item(i).StartTime += num2;
			p1.Pulses.get_Item(i).EndTime += num2;
		}
	}

	private SingSchedule BuildSchedule(System.Random p1, TaiWuXiShuaiCaptureGridInfo p2, float p3)
	{
		int cricketSingGradeParam = TaiWuXiShuaiUIUtility.GetCricketSingGradeParam((p2.CricketInfo == null) ? 1 : p2.CricketInfo.Grade);
		int num = NextInclusive(p1, (m_config == null) ? 1 : m_config.SegmentCountMin, (m_config == null) ? 3 : m_config.SegmentCountMax);
		float pitch = 1f;
		float size = 0.5f;
		if (TaiWuXiShuaiUIUtility.TryGetSingParams(p2.CricketInfo, out var p4, out var p5))
		{
			pitch = TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingPitch(p4);
			size = TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingSize(p5);
		}
		SingSchedule singSchedule = new SingSchedule
		{
			Pitch = pitch,
			Size = size
		};
		float num2 = p3;
		for (int i = 0; i < num; i++)
		{
			if (i > 0)
			{
				num2 += NextFloat(p1, 0.6f, 1.8f);
			}
			int p6 = (cricketSingGradeParam + 1) * 2;
			int p7 = (cricketSingGradeParam + 1) * 4 - 1;
			int num3 = NextInclusive(p1, p6, p7);
			for (int j = 0; j < 12; j++)
			{
				if (num3 <= 0)
				{
					break;
				}
				float num4 = NextFloat(p1, (float)cricketSingGradeParam * 0.1f + 0.67f, (float)cricketSingGradeParam * 0.1f + 1f);
				if (num3 >= 80)
				{
					num4 += 0.67f;
				}
				singSchedule.Pulses.Add(new SingPulse
				{
					Index = m_nextPulseIndex++,
					SegmentIndex = i,
					StartTime = num2,
					EndTime = num2 + num4,
					Level = Mathf.Clamp(num3, 1, 100)
				});
				num2 += num4;
				num3 = GetNextLevel(p1, num3, cricketSingGradeParam);
			}
		}
		return singSchedule;
	}

	private static int GetNextLevel(System.Random p1, int p2, int p3)
	{
		int num = p3 * 2 + 10;
		double num2 = p1.NextDouble();
		if (p2 < 80)
		{
			if (num2 < 0.1)
			{
				return 80;
			}
			if (!(num2 < 0.8))
			{
				return Mathf.Max(0, p2 - num);
			}
			return Mathf.Min(100, p2 + num);
		}
		if (num2 < 0.1)
		{
			return 0;
		}
		if (!(num2 < 0.8))
		{
			return Mathf.Min(100, p2 + num);
		}
		return Mathf.Max(0, p2 - num);
	}

	private static void Shuffle<T>(System.Random p1, List<T> p2)
	{
		for (int num = p2.Count - 1; num > 0; num--)
		{
			int index = p1.Next(num + 1);
			T value = p2.get_Item(num);
			p2.set_Item(num, p2.get_Item(index));
			p2.set_Item(index, value);
		}
	}

	private static int NextInclusive(System.Random p1, int p2, int p3)
	{
		if (p3 < p2)
		{
			int num = p2;
			p2 = p3;
			p3 = num;
		}
		if (p2 != p3)
		{
			return p1.Next(p2, p3 + 1);
		}
		return p2;
	}

	private static float NextFloat(System.Random p1, float p2, float p3)
	{
		if (p3 < p2)
		{
			float num = p2;
			p2 = p3;
			p3 = num;
		}
		return p2 + (p3 - p2) * (float)p1.NextDouble();
	}
}
