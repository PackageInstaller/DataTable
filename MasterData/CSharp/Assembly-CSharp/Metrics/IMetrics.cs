namespace Metrics;

public interface IMetrics
{
	void Inc(string name, double value = 1.0, params (string k, string v)[] tags);

	void Observe(string name, double value, params (string k, string v)[] tags);
}
