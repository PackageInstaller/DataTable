namespace GCloud
{
	public class NetworkService : INetworkService
	{
		public static readonly NetworkService Instance = new NetworkService();

		public event NetworkStateChanged NetworkChangedEvent;

		private NetworkService()
		{
			GCloudTarget.Instance.TXNetworkChangedEvent += onNetworkStateChanged;
		}

		public NetworkState GetNetworkState()
		{
			return GCloudTarget.Instance.GetNetworkState();
		}

		public DetailNetworkInfo GetDetailNetworkInfo()
		{
			return GCloudTarget.Instance.GetDetailNetworkInfo();
		}

		private void onNetworkStateChanged(NetworkState state)
		{
			if (NetworkChangedEvent != null)
			{
				NetworkChangedEvent(state);
			}
		}
	}
}
