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

	public TaiWuXiShuaiCaptureSingRuntime(TaiWuXiShuaiCaptureSessionInfo _1, ConfigDataTaiWuXiShuaiCaptureSingInfo _1)
	{
		m_config = _1;
		if (_1 != null && _1.GridInfos != null)
		{
			System.Random random = new System.Random((int)(_1.SessionId ^ (_1.SessionId >> 32)));
			List<TaiWuXiShuaiCaptureGridInfo> list = new List<TaiWuXiShuaiCaptureGridInfo>(_1.GridInfos);
			Shuffle(random, list);
			List<TaiWuXiShuaiCaptureGridInfo> list2 = list.FindAll((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo2) => taiWuXiShuaiCaptureGridInfo2 != null && !taiWuXiShuaiCaptureGridInfo2.IsKingGrid);
			Shuffle(random, list2);
			int num = Mathf.Min(list2.Count, NextInclusive(random, _1?.SilentCountMin ?? 2, _1?.SilentCountMax ?? 3));
			HashSet<int> silentGridIndexes = new HashSet<int>();
			for (int num2 = 0; num2 < num; num2++)
			{
				silentGridIndexes.Add(list2.get_Item(num2).GridIndex);
			}
			List<TaiWuXiShuaiCaptureGridInfo> list3 = list.FindAll((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo2) => taiWuXiShuaiCaptureGridInfo2 != null && !silentGridIndexes.Contains(taiWuXiShuaiCaptureGridInfo2.GridIndex));
			Shuffle(random, list3);
			int num3 = Mathf.Min(list3.Count, NextInclusive(random, _1?.EarlySingerMin ?? 3, _1?.EarlySingerMax ?? 6));
			for (int num4 = 0; num4 < list3.Count; num4++)
			{
				TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo = list3.get_Item(num4);
				int num5 = ((num4 >= num3) ? (_1?.LateStartTimeMinMs ?? 15000) : 0);
				int num6 = ((num4 < num3) ? (_1?.EarlyStartTimeMaxMs ?? 7500) : (_1?.LateStartTimeMaxMs ?? 30000));
				float num7 = (float)NextInclusive(random, num5, num6) / 1000f;
				m_schedules.set_Item(taiWuXiShuaiCaptureGridInfo.GridIndex, BuildSchedule(random, taiWuXiShuaiCaptureGridInfo, num7));
			}
		}
	}

	public bool GetState(TaiWuXiShuaiCaptureGridInfo _1, float _1, float _1, out int _1, out float _1, out float _1, out float _1, out int _1)
	{
		_1 = 0;
		_1 = 1f;
		_1 = 0f;
		_1 = 0f;
		_1 = -1;
		if (_1 == null || !m_schedules.TryGetValue(_1.GridIndex, out var value))
		{
			return false;
		}
		float num = (float)((m_config == null) ? 80 : m_config.ForceLoudProgress) / 100f;
		int num2 = ((m_config == null) ? 80 : m_config.LoudLevel);
		for (int i = 0; i < value.Pulses.Count; i++)
		{
			SingPulse singPulse = value.Pulses.get_Item(i);
			if (!(_1 < singPulse.StartTime) && !(_1 >= singPulse.EndTime))
			{
				if (_1 >= num && value.ForcedLoudSegments.Add(singPulse.SegmentIndex) && singPulse.Level < num2)
				{
					EnterForcedLoudState(value, i, _1, num2);
				}
				_1 = singPulse.Level;
				_1 = value.Pitch;
				_1 = value.Size;
				_1 = singPulse.EndTime - singPulse.StartTime;
				_1 = singPulse.Index;
				return true;
			}
		}
		return false;
	}

	private void EnterForcedLoudState(SingSchedule _1, int _1, float _1, int _1)
	{
		SingPulse singPulse = _1.Pulses.get_Item(_1);
		float num = singPulse.EndTime - singPulse.StartTime + 0.67f;
		float num2 = _1 + num - singPulse.EndTime;
		singPulse.Index = m_nextPulseIndex++;
		singPulse.StartTime = _1;
		singPulse.EndTime = _1 + num;
		singPulse.Level = _1;
		for (int i = _1 + 1; i < _1.Pulses.Count; i++)
		{
			_1.Pulses.get_Item(i).StartTime += num2;
			_1.Pulses.get_Item(i).EndTime += num2;
		}
	}

	private SingSchedule BuildSchedule(System.Random _1, TaiWuXiShuaiCaptureGridInfo _1, float _1)
	{
		int cricketSingGradeParam = TaiWuXiShuaiUIUtility.GetCricketSingGradeParam((_1.CricketInfo == null) ? 1 : _1.CricketInfo.Grade);
		int num = NextInclusive(_1, (m_config == null) ? 1 : m_config.SegmentCountMin, (m_config == null) ? 3 : m_config.SegmentCountMax);
		float pitch = 1f;
		float size = 0.5f;
		if (TaiWuXiShuaiUIUtility.TryGetSingParams(_1.CricketInfo, out var _2, out var _3))
		{
			pitch = TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingPitch(_2);
			size = TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingSize(_3);
		}
		SingSchedule singSchedule = new SingSchedule
		{
			Pitch = pitch,
			Size = size
		};
		float num2 = _1;
		for (int i = 0; i < num; i++)
		{
			if (i > 0)
			{
				num2 += NextFloat(_1, 0.6f, 1.8f);
			}
			int num3 = (cricketSingGradeParam + 1) * 2;
			int num4 = (cricketSingGradeParam + 1) * 4 - 1;
			int num5 = NextInclusive(_1, num3, num4);
			for (int j = 0; j < 12; j++)
			{
				if (num5 <= 0)
				{
					break;
				}
				float num6 = NextFloat(_1, (float)cricketSingGradeParam * 0.1f + 0.67f, (float)cricketSingGradeParam * 0.1f + 1f);
				if (num5 >= 80)
				{
					num6 += 0.67f;
				}
				singSchedule.Pulses.Add(new SingPulse
				{
					Index = m_nextPulseIndex++,
					SegmentIndex = i,
					StartTime = num2,
					EndTime = num2 + num6,
					Level = Mathf.Clamp(num5, 1, 100)
				});
				num2 += num6;
				num5 = GetNextLevel(_1, num5, cricketSingGradeParam);
			}
		}
		return singSchedule;
	}

	private static int GetNextLevel(System.Random _1, int _1, int _1)
	{
		int num = _1 * 2 + 10;
		double num2 = _1.NextDouble();
		if (_1 < 80)
		{
			if (num2 < 0.1)
			{
				return 80;
			}
			if (!(num2 < 0.8))
			{
				return Mathf.Max(0, _1 - num);
			}
			return Mathf.Min(100, _1 + num);
		}
		if (num2 < 0.1)
		{
			return 0;
		}
		if (!(num2 < 0.8))
		{
			return Mathf.Min(100, _1 + num);
		}
		return Mathf.Max(0, _1 - num);
	}

	private static void Shuffle<T>(System.Random _1, List<T> _1)
	{
		for (int num = _1.Count - 1; num > 0; num--)
		{
			int index = _1.Next(num + 1);
			T value = _1.get_Item(num);
			_1.set_Item(num, _1.get_Item(index));
			_1.set_Item(index, value);
		}
	}

	private static int NextInclusive(System.Random _1, int _1, int _1)
	{
		if (_1 < _1)
		{
			int num = _1;
			_1 = _1;
			_1 = num;
		}
		if (_1 != _1)
		{
			return _1.Next(_1, _1 + 1);
		}
		return _1;
	}

	private static float NextFloat(System.Random _1, float _1, float _1)
	{
		if (_1 < _1)
		{
			float num = _1;
			_1 = _1;
			_1 = num;
		}
		return _1 + (_1 - _1) * (float)_1.NextDouble();
	}
}
