namespace GCloud
{
	public class GCloudTarget : ApolloObject
	{
		public static GCloudTarget Instance = new GCloudTarget();

		private byte[] detailData = new byte[256];

		private DetailNetworkInfo detailInfo = new DetailNetworkInfo();

		public event NetworkStateChangedNotify TXNetworkChangedEvent;

		private GCloudTarget()
			: base(reflectible: false, acceptMonoBehaviour: true)
		{
		}

		public void Initialize()
		{
			gcloud_target_unity_enable_ui_update();
			setNetworkChangedCallback();
		}

		public Type GetType(string name)
		{
			Type type = Type.GetType(name);
			if (type != null)
			{
				return type;
			}
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType(name);
				if (type != null)
				{
					return type;
				}
			}
			return null;
		}

		protected override void OnUpdate(float deltaTime)
		{
			gcloud_target_unity_update();
		}

		public NetworkState GetNetworkState()
		{
			return gcloud_network_GetNetworkState();
		}

		public DetailNetworkInfo GetDetailNetworkInfo()
		{
			if (gcloud_network_GetDetailNetworkInfo(detailData, 256))
			{
				detailInfo.Decode(detailData);
			}
			return detailInfo;
		}

		private void setNetworkChangedCallback()
		{
			gcloud_network_SetNetworkChangedCallback(onNetworkChanged);
		}

		[MonoPInvokeCallback(typeof(NetworkStateChangedNotify))]
		private static void onNetworkChanged(NetworkState state)
		{
			if (Instance.TXNetworkChangedEvent != null)
			{
				Instance.TXNetworkChangedEvent(state);
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_target_unity_enable_ui_update();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_target_unity_update();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern NetworkState gcloud_network_GetNetworkState();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_network_GetDetailNetworkInfo(byte[] data, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_network_SetNetworkChangedCallback([MarshalAs(UnmanagedType.FunctionPtr)] NetworkStateChangedNotify callback);
	}
}
