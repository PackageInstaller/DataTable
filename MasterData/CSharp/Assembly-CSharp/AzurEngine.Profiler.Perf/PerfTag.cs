using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Profiling;

namespace AzurEngine.Profiler.Perf;

public sealed class PerfTag
{
	public readonly struct TagStats(string name, ProfilerCategory cat, int count, double last, double avg, double min, double max)
	{
		public readonly string Name = name;

		public readonly ProfilerCategory Category = cat;

		public readonly int SampleCount = count;

		public readonly double LastMs = last;

		public readonly double AvgMs = avg;

		public readonly double MinMs = min;

		public readonly double MaxMs = max;
	}

	private ProfilerRecorder _recorder;

	public string name { get; }

	public ProfilerCategory category { get; }

	public ProfilerMarker marker { get; }

	public bool recording => _recorder.Valid;

	public PerfTag(string name, ProfilerCategory? category = null)
	{
		this.name = name;
		this.category = category ?? ProfilerCategory.Scripts;
		marker = new ProfilerMarker(this.category, this.name);
		PerfTagRegistry.Register(this);
	}

	[MethodImpl((MethodImplOptions)256)]
	public void Begin()
	{
	}

	[MethodImpl((MethodImplOptions)256)]
	public void Begin(string meta)
	{
	}

	[MethodImpl((MethodImplOptions)256)]
	public void End()
	{
	}

	public Scope Auto()
	{
		return PerfScope.Auto(this, (Dictionary<string, object>)null);
	}

	public void EnableRecording(int capacity = 128)
	{
		if (!_recorder.Valid)
		{
			_recorder = ProfilerRecorder.StartNew(category, name, capacity);
		}
	}

	public void DisableRecording()
	{
		if (_recorder.Valid)
		{
			_recorder.Dispose();
		}
	}

	public bool TryGetStats(out TagStats stats, bool full = true)
	{
		if (!_recorder.Valid || _recorder.Count == 0)
		{
			stats = default;
			return false;
		}
		if (!full)
		{
			double num = (double)_recorder.LastValue / 1000000.0;
			stats = new TagStats(name, category, _recorder.Count, num, num, num, num);
			return true;
		}
		ProfilerRecorderSample[] array = _recorder.ToArray();
		if (array.Length == 0)
		{
			stats = default;
			return false;
		}
		double num2 = 0.0;
		double num3 = double.MaxValue;
		double num4 = 0.0;
		for (int i = 0; i < array.Length; i++)
		{
			double num5 = (double)array[i].Value / 1000000.0;
			num2 += num5;
			if (num5 < num3)
			{
				num3 = num5;
			}
			if (num5 > num4)
			{
				num4 = num5;
			}
		}
		double avg = num2 / (double)array.Length;
		double last = (double)_recorder.LastValue / 1000000.0;
		stats = new TagStats(name, category, array.Length, last, avg, num3, num4);
		return true;
	}
}
