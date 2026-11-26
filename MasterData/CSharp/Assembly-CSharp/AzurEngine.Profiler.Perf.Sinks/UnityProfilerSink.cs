using System;
using System.Collections.Generic;
using Unity.Profiling;

namespace AzurEngine.Profiler.Perf.Sinks;

public sealed class UnityProfilerSink : IExternalScopeSink
{
	private static object s_ThreadStateToken = new object();

	[ThreadStatic]
	private static object s_CurrentThreadStateToken;

	[ThreadStatic]
	private static Stack<ProfilerMarker> _markerStack;

	public void OnBegin(ScopeRuntime.Frame frame)
	{
		EnsureThreadState();
		if (_markerStack == null)
		{
			_markerStack = new Stack<ProfilerMarker>(32);
		}
		ProfilerMarker profilerMarker = new ProfilerMarker(frame.Name);
		_markerStack.Push(profilerMarker);
	}

	public void OnEnd(in ExternalScopeEvent e)
	{
		EnsureThreadState();
		if (_markerStack != null && _markerStack.Count > 0)
		{
			_markerStack.Pop();
		}
	}

	private static void EnsureThreadState()
	{
		if (s_CurrentThreadStateToken != s_ThreadStateToken)
		{
			_markerStack = null;
			s_CurrentThreadStateToken = s_ThreadStateToken;
		}
	}

	void IExternalScopeSink.OnEnd(in ExternalScopeEvent e)
	{
		OnEnd(in e);
	}
}
