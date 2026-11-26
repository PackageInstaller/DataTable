using System;
using System.Collections.Generic;
using System.Diagnostics;
using AzurEngine.Profiler.Perf.Sinks;

namespace AzurEngine.Profiler.Perf;

public readonly struct ExternalBackendPerfSampler : IDisposable
{
	private readonly string _name;

	private readonly long _id;

	private readonly bool _enabled = ExternalScopeSamplerConfig.Enabled;

	private readonly IExternalScopeSink _sink;

	public static readonly ExternalBackendPerfSampler Null;

	private readonly ScopeRuntime.Frame _frame;

	internal ExternalBackendPerfSampler(string name, bool disablePrint, in Dictionary<string, object> extra, double thresholdMs, IExternalScopeSink sink)
	{
		if (!_enabled)
		{
			_name = null;
			_sink = null;
			_id = -1L;
			_frame = default;
		}
		else
		{
			_name = name ?? "(Unnamed)";
			_sink = sink;
			long timestamp = Stopwatch.GetTimestamp();
			_frame = ScopeRuntime.Push(_name, thresholdMs, disablePrint, extra, _sink, timestamp, out var _, out var id);
			_id = id;
		}
	}

	public void Begin()
	{
		_sink?.OnBegin(_frame);
	}

	public void Dispose()
	{
		End(null);
	}

	public void End(Dictionary<string, object> extra)
	{
		if (_enabled)
		{
			long timestamp = Stopwatch.GetTimestamp();
			if (!_frame.DetachRoot)
			{
				ScopeRuntime.Pop();
			}
			ScopeRuntime.Frame frame = _frame;
			frame.MergeExtra(extra);
			ExternalScopeEvent e = new ExternalScopeEvent(frame.Name, frame.StartTicks, timestamp, frame.Depth, frame.ThreadId, frame.ParentId, frame.Id, frame.ParentStartTicks, frame.ThresholdMs, frame.DisablePrint, frame.ChannelName, frame.Extra);
			_sink?.OnEnd(in e);
		}
	}
}
