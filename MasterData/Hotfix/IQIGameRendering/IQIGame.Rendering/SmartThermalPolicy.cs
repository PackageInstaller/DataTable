using System;

namespace IQIGame.Rendering;

internal sealed class SmartThermalPolicy
{
	private int _baseFps;

	private int _frameSteps;

	private int _middleFps;

	private int _floorFps;

	private int _refreshRate;

	private int _trialPrevious = -1;

	private float _dwell;

	private bool _cadenceTrial;

	private bool _cadenceObservation;

	public bool Enabled { get; private set; }

	public int Level { get; private set; }

	public int Decision { get; private set; }

	public float HeatSeconds { get; private set; }

	public float StableSeconds { get; private set; }

	public float TrialRemaining { get; private set; }

	public float RetryDelay { get; private set; }

	public int FrameLevel => Math.Min(Level, _frameSteps);

	internal int FrameSteps => _frameSteps;

	public int ResolutionLevel => Math.Min(2, Math.Max(0, Level - _frameSteps));

	public int AdditionalLightLimit
	{
		get
		{
			if (Level <= _frameSteps + 2)
			{
				return 0;
			}
			return 2;
		}
	}

	public float Scale => 1f - (float)ResolutionLevel * 0.05f;

	public int TargetFps => FpsAt(Level);

	internal float TargetFrameBudgetMs => FrameBudgetAt(Level);

	private float FrameBudgetAt(int level)
	{
		int num = FpsAt(level);
		if (_refreshRate <= 0)
		{
			return 1000f / (float)num;
		}
		return 1000f * (float)Math.Ceiling((double)_refreshRate / (double)num) / (float)_refreshRate;
	}

	private int FpsAt(int level)
	{
		if (level != 0 && _frameSteps != 0)
		{
			if (_frameSteps != 2 || level != 1)
			{
				return _floorFps;
			}
			return _middleFps;
		}
		return _baseFps;
	}

	public void Start(int baseFps)
	{
		Start(baseFps, 0);
	}

	public void Start(int baseFps, int refreshRate)
	{
		Stop();
		_baseFps = ((baseFps > 0) ? baseFps : 60);
		_refreshRate = ((refreshRate >= 30 && refreshRate <= 1000) ? refreshRate : 0);
		float num = 1000f / FrameBudgetAt(0);
		_floorFps = Math.Min(_baseFps, 30);
		_middleFps = _floorFps;
		if (refreshRate >= 30 && refreshRate <= 1000 && _baseFps > 30)
		{
			int num2 = refreshRate;
			int num3 = 0;
			for (int i = 1; i <= refreshRate / 30; i++)
			{
				if (refreshRate % i == 0)
				{
					int num4 = refreshRate / i;
					if ((float)num4 < num - 0.001f && num4 >= 30)
					{
						num2 = Math.Min(num2, num4);
						num3 = Math.Max(num3, num4);
					}
				}
			}
			if (num3 > 0)
			{
				_floorFps = num2;
				_middleFps = num3;
			}
		}
		_frameSteps = ((num > (float)_floorFps + 0.001f) ? ((_middleFps <= _floorFps) ? 1 : 2) : 0);
		Enabled = true;
	}

	public void Stop()
	{
		Enabled = false;
		int level = (Decision = 0);
		Level = level;
		_trialPrevious = -1;
		_cadenceTrial = false;
		float num2 = (RetryDelay = (_dwell = 0f));
		float num4 = (TrialRemaining = num2);
		float heatSeconds = (StableSeconds = num4);
		HeatSeconds = heatSeconds;
	}

	internal void RestoreRestriction(int level, float retryDelay)
	{
		if (Enabled)
		{
			Level = Math.Max(0, Math.Min(level, _frameSteps + 3));
			RetryDelay = Math.Max(0f, retryDelay);
			_dwell = ((AdditionalLightLimit > 0) ? 180 : 60);
			float num = (TrialRemaining = 0f);
			float heatSeconds = (StableSeconds = num);
			HeatSeconds = heatSeconds;
			_trialPrevious = -1;
			Decision = 0;
		}
	}

	public void SuspendObservation()
	{
		if (_trialPrevious >= 0)
		{
			Level = _trialPrevious;
			_trialPrevious = -1;
			RetryDelay = 180f;
			_dwell = 60f;
		}
		float num = (TrialRemaining = 0f);
		float heatSeconds = (StableSeconds = num);
		HeatSeconds = heatSeconds;
		Decision = 0;
	}

	internal void RemoveLightRestriction()
	{
		if (Level > _frameSteps + 2)
		{
			Level = _frameSteps + 2;
		}
		if (_trialPrevious > _frameSteps + 2)
		{
			_trialPrevious = -1;
			TrialRemaining = 0f;
		}
		float stableSeconds = (HeatSeconds = 0f);
		StableSeconds = stableSeconds;
	}

	public void Tick(float seconds, bool hot, bool severe, bool known, bool cool, float gpuMs, float cpuMs)
	{
		Tick(seconds, hot, severe, known, cool, gpuMs, cpuMs, allowResolution: true, allowLight: false, blockRecovery: false, float.NaN);
	}

	public void Tick(float seconds, bool hot, bool severe, bool known, bool cool, float gpuMs, float cpuMs, bool allowResolution, bool allowLight, bool blockRecovery, float frameMs)
	{
		Decision = 0;
		if (!Enabled || !Finite(seconds) || seconds <= 0f)
		{
			return;
		}
		seconds = Math.Min(seconds, 2f);
		RetryDelay = Math.Max(0f, RetryDelay - seconds);
		_dwell = Math.Max(0f, _dwell - seconds);
		bool flag = Finite(gpuMs) && gpuMs > 0f && Finite(cpuMs) && cpuMs > 0f;
		bool flag2 = Finite(frameMs) && frameMs >= TargetFrameBudgetMs * 0.9f && frameMs <= TargetFrameBudgetMs * 1.05f;
		bool num;
		if (_trialPrevious >= 0)
		{
			if (!((hot || !known || !cool) | blockRecovery) && (!Finite(frameMs) || !(frameMs > 0f) || flag2))
			{
				if (!_cadenceTrial)
				{
					if (flag)
					{
						num = Math.Max(gpuMs, cpuMs) > TargetFrameBudgetMs * 0.95f;
						goto IL_013f;
					}
				}
				else if (flag2 && !OverBudget(gpuMs, TargetFrameBudgetMs * 0.95f))
				{
					num = OverBudget(cpuMs, TargetFrameBudgetMs * 0.95f);
					goto IL_013f;
				}
			}
			goto IL_0141;
		}
		if (hot & known)
		{
			StableSeconds = 0f;
			HeatSeconds += seconds;
			bool flag3 = Level < _frameSteps || ((Level < _frameSteps + 2) & allowResolution) || ((Level == _frameSteps + 2) & allowLight);
			if ((HeatSeconds >= (float)(severe ? 10 : 30) && _dwell <= 0f) & flag3)
			{
				Level++;
				Decision = 1;
				HeatSeconds = 0f;
				_dwell = ((AdditionalLightLimit > 0) ? 180 : 60);
			}
			return;
		}
		HeatSeconds = 0f;
		float num2 = 1f - (float)Math.Min(2, Math.Max(0, Level - 1 - _frameSteps)) * 0.05f;
		float num3 = gpuMs * (num2 / Scale) * (num2 / Scale);
		bool flag4 = ((!flag && Level > 0) & flag2) && !OverBudget(num3, TargetFrameBudgetMs * 0.8f) && !OverBudget(cpuMs, TargetFrameBudgetMs * 0.8f);
		if (_cadenceObservation != flag4)
		{
			StableSeconds = 0f;
		}
		_cadenceObservation = flag4;
		bool flag5 = ((Level > 0) & known & cool) && !blockRecovery && RetryDelay <= 0f && (flag4 || (flag && Math.Max(num3, cpuMs) < FrameBudgetAt(Level - 1) * 0.8f));
		StableSeconds = (flag5 ? (StableSeconds + seconds) : 0f);
		if (StableSeconds >= (float)(flag4 ? 300 : 120) && _dwell <= 0f)
		{
			_cadenceTrial = flag4;
			_trialPrevious = Level;
			Level--;
			Decision = 2;
			TrialRemaining = 30f;
			StableSeconds = 0f;
			_dwell = 60f;
		}
		return;
		IL_0141:
		Level = _trialPrevious;
		_trialPrevious = -1;
		TrialRemaining = 0f;
		RetryDelay = 180f;
		_dwell = 60f;
		float stableSeconds = (HeatSeconds = 0f);
		StableSeconds = stableSeconds;
		Decision = 3;
		return;
		IL_013f:
		if (!num)
		{
			TrialRemaining = Math.Max(0f, TrialRemaining - seconds);
			if (TrialRemaining == 0f)
			{
				_trialPrevious = -1;
			}
			return;
		}
		goto IL_0141;
	}

	internal static bool Finite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	private static bool OverBudget(float value, float budget)
	{
		if (Finite(value) && value > 0f)
		{
			return value >= budget;
		}
		return false;
	}
}
