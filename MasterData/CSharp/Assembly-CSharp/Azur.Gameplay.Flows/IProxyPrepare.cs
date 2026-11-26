namespace Azur.Gameplay.Flows;

public interface IProxyPrepare
{
	void PrepareProxy();

	bool ProxyPrepared();

	float GetPrepareProgress();
}
