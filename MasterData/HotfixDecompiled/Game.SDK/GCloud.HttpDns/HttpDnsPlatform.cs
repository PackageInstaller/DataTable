namespace GCloud.HttpDns
{
	public class HttpDnsPlatform : MonoBehaviour
	{
		private static HttpDnsPlatform instance;

		public static HttpDnsPlatform Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new GameObject("HttpDNS_WinGameObject").AddComponent<HttpDnsPlatform>();
				}
				return instance;
			}
		}

		public void init()
		{
			UnityEngine.Debug.Log("HttpDnsPlatform init call finish!");
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
