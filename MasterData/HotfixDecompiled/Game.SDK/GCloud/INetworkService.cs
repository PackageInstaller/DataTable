namespace GCloud
{
	public interface INetworkService
	{
		event NetworkStateChanged NetworkChangedEvent;

		NetworkState GetNetworkState();

		DetailNetworkInfo GetDetailNetworkInfo();
	}
}
