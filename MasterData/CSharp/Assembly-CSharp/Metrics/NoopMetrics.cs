namespace Metrics;

public sealed class NoopMetrics : IMetrics
{
	public void Inc(string name, double value = 1.0, params (string k, string v)[] tags)
	{
	}

	public void Observe(string name, double value, params (string k, string v)[] tags)
	{
	}
}
