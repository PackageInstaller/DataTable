using System;

namespace AzurEngine.Profiler.Perf.Sinks;

public sealed class ExternalMultiSink : IExternalScopeSink
{
	private readonly IExternalScopeSink[] _sinks;

	public ExternalMultiSink(params IExternalScopeSink[] sinks)
	{
		_sinks = sinks ?? Array.Empty<IExternalScopeSink>();
	}

	public void OnBegin(ScopeRuntime.Frame frame)
	{
		for (int i = 0; i < _sinks.Length; i++)
		{
			_sinks[i]?.OnBegin(frame);
		}
	}

	public void OnEnd(in ExternalScopeEvent e)
	{
		for (int i = 0; i < _sinks.Length; i++)
		{
			_sinks[i]?.OnEnd(in e);
		}
	}

	void IExternalScopeSink.OnEnd(in ExternalScopeEvent e)
	{
		OnEnd(in e);
	}
}
