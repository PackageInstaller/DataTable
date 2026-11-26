namespace AzurEngine.Profiler.Perf.Sinks;

public interface IExternalScopeSink
{
	void OnBegin(ScopeRuntime.Frame frame);

	void OnEnd(in ExternalScopeEvent e);
}
