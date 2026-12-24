namespace RemoteFileExplorer
{
	public class FileExplorerClient : MonoBehaviour
	{
		private static FileExplorerClient instance;

		private Client m_Client;

		private Robot m_Robot;

		public string host;

		public readonly int port = 8083;

		public bool connectOnStart;

		public bool autoReconnect;

		public float reconnectInterval = 1f;

		public static FileExplorerClient Instance
		{
			get
			{
				if (instance == null)
				{
					instance = UnityEngine.Object.FindObjectOfType<FileExplorerClient>();
					if (instance == null)
					{
						instance = new GameObject(typeof(FileExplorerClient).Name).AddComponent<FileExplorerClient>();
						UnityEngine.Object.DontDestroyOnLoad(instance);
					}
				}
				return instance;
			}
		}

		private void Awake()
		{
			m_Client = new Client();
			m_Robot = new Robot(m_Client);
			Client client = m_Client;
			client.OnReceiveCommand = (Action<Command>)Delegate.Combine(client.OnReceiveCommand, new Action<Command>(OnReceiveCommand));
			m_Client.OnConnectStatusChanged += OnConnectStatusChanged;
		}

		private void Start()
		{
			if (connectOnStart)
			{
				StartConnect();
			}
		}

		public void StartConnect()
		{
			Log.Debug($"[DATA] Trying to connect to {host}:{port}");
			m_Client.StartConnect(host, port);
			StartCoroutine(WaitForConnect());
		}

		private IEnumerator WaitForConnect()
		{
			while (m_Client.Status != ConnectStatus.Connected)
			{
				if (m_Client.Status == ConnectStatus.Disconnect)
				{
					Log.Debug("[DATA] Connect failed!");
					if (autoReconnect)
					{
						yield return new WaitForSeconds(reconnectInterval);
						StartConnect();
					}
					yield break;
				}
				yield return null;
			}
			Log.Debug("[DATA] Connected! Sending registration info...");
			SendRegistration();
		}

		private void SendRegistration()
		{
			if (m_Client.CurrentClient == null || !m_Client.CurrentClient.Connected)
			{
				return;
			}
			try
			{
				string s = "{\"type\":\"client\",\"name\":\"UnityClient\"}\n";
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				NetworkStream stream = m_Client.CurrentClient.GetStream();
				stream.Write(bytes, 0, bytes.Length);
				stream.Flush();
				Log.Debug("[DATA] Registration info sent!");
			}
			catch (Exception ex)
			{
				Log.Debug("[DATA] Failed to send registration: " + ex.Message);
			}
		}

		private void Update()
		{
			if (m_Client != null)
			{
				m_Client.Update();
			}
			Coroutines.Update();
		}

		public void OnReceiveCommand(Command command)
		{
			m_Robot.Execute(command);
		}

		public void OnConnectStatusChanged(ConnectStatus status)
		{
			Log.Debug("[DATA] Client connect status changed: " + status);
			if (status == ConnectStatus.Disconnect && autoReconnect)
			{
				StartCoroutine(ReconnectDelayed());
			}
		}

		private IEnumerator ReconnectDelayed()
		{
			yield return new WaitForSeconds(reconnectInterval);
			StartConnect();
		}

		private void OnDestroy()
		{
			if (m_Client != null)
			{
				Coroutines.StopAll(this);
				Client client = m_Client;
				client.OnReceiveCommand = (Action<Command>)Delegate.Remove(client.OnReceiveCommand, new Action<Command>(OnReceiveCommand));
				m_Client.OnConnectStatusChanged -= OnConnectStatusChanged;
				m_Client.Close();
			}
		}
	}
}
