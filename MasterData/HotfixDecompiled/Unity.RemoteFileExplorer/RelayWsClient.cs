public class RelayWsClient : MonoBehaviour
{
	[Serializable]
	private class WSMessage
	{
		public string cmd;

		public string device_id;

		public string type;

		public string name;

		public string target;

		public string from;

		public string payload;

		public string target_path;

		public string platform;

		public string user_name;

		public string machine_name;

		public string device_model;

		public string os;

		public string ip;

		public string product_name;

		public string app_version;

		public string process_id;

		public string launch_time;

		public string res_root_rel;
	}

	public const string LocalServerUrl = "ws://127.0.0.1:8084";

	public const string TeamServerUrl = "ws://21.245.83.176:8080";

	public const string DefaultServerUrl = "ws://21.91.218.52:8084";

	private static readonly string[] BuiltinServerUrls = new string[2] { "ws://21.245.83.176:8080", "ws://21.91.218.52:8084" };

	[Header("Server URL (ws://IP:PORT)")]
	public string serverUrl = "ws://21.245.83.176:8080";

	public static readonly List<string> ServerUrls = new List<string>();

	public static float ConnectTimeoutSeconds = 5f;

	public static string UserTag = string.Empty;

	public static Func<string> DataRootProvider;

	public static Func<string> ResRootRelProvider;

	private const float RetryIntervalSeconds = 5f;

	private const float RetryIntervalMaxSeconds = 60f;

	private const int MaxRetryRounds = 3;

	private int retryRound;

	private bool destroyed;

	private bool started;

	private WebSocket ws;

	private UnityEngine.Coroutine connectRoutine;

	private Robot robot;

	private WsSocketAdapter socketAdapter;

	private string root;

	private FileStream current;

	public static string ResRootRel
	{
		get
		{
			if (ResRootRelProvider != null)
			{
				try
				{
					return ResRootRelProvider() ?? string.Empty;
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogWarning("[WS] ResRootRelProvider 执行失败: " + ex.Message);
				}
			}
			return string.Empty;
		}
	}

	public static string DataRoot
	{
		get
		{
			if (DataRootProvider != null)
			{
				try
				{
					string text = DataRootProvider();
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogWarning("[WS] DataRootProvider 执行失败，回退 persistentDataPath: " + ex.Message);
				}
			}
			return Application.persistentDataPath;
		}
	}

	public static RelayWsClient Instance { get; private set; }

	public string CurrentServerUrl { get; private set; }

	public RelayChannelHub Channels { get; private set; }

	public bool IsConnected
	{
		get
		{
			if (ws != null)
			{
				return ws.State == WebSocketState.Open;
			}
			return false;
		}
	}

	public static event Action<RelayWsClient> Created;

	public static event Action<string> ConnectSucceeded;

	public static event Action<List<string>> AllServersFailed;

	public static RelayWsClient GetOrCreate()
	{
		if (Instance != null)
		{
			return Instance;
		}
		GameObject gameObject = new GameObject("RelayWsClient");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		return gameObject.AddComponent<RelayWsClient>();
	}

	public static void SetServerUrls(IEnumerable<string> urls)
	{
		ServerUrls.Clear();
		if (urls == null)
		{
			return;
		}
		foreach (string url in urls)
		{
			string text = NormalizeUrl(url);
			if (!string.IsNullOrEmpty(text) && !ServerUrls.Contains(text))
			{
				ServerUrls.Add(text);
			}
		}
	}

	private static string NormalizeUrl(string url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		string text = url.Trim();
		if (text.StartsWith("ws://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("wss://", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return "ws://" + text;
	}

	private List<string> GetCandidateUrls()
	{
		if (ServerUrls.Count > 0)
		{
			return new List<string>(ServerUrls);
		}
		List<string> list = new List<string>();
		string[] builtinServerUrls = BuiltinServerUrls;
		for (int i = 0; i < builtinServerUrls.Length; i++)
		{
			string text = NormalizeUrl(builtinServerUrls[i]);
			if (!string.IsNullOrEmpty(text) && !list.Contains(text))
			{
				list.Add(text);
			}
		}
		if (list.Count == 0)
		{
			list.Add(NormalizeUrl(serverUrl) ?? "ws://21.91.218.52:8084");
		}
		return list;
	}

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		Instance = this;
		Channels = new RelayChannelHub(SendResponse);
		Created?.Invoke(this);
	}

	private void Start()
	{
		if (!(Instance != this))
		{
			started = true;
			InitRemote();
			StartConnectSequence();
		}
	}

	private void StartConnectSequence()
	{
		if (connectRoutine != null)
		{
			StopCoroutine(connectRoutine);
		}
		connectRoutine = StartCoroutine(ConnectSequence());
	}

	public bool RestartConnect()
	{
		if (destroyed || this == null)
		{
			return false;
		}
		if (IsConnected)
		{
			UnityEngine.Debug.Log("[WS] 已连接中转服务器: " + CurrentServerUrl);
			return true;
		}
		retryRound = 0;
		CancelInvoke("Reconnect");
		CloseSocket();
		UnityEngine.Debug.Log("[WS] 手动重新连接中转服务器");
		StartConnectSequence();
		return true;
	}

	public static bool ConnectNow()
	{
		RelayWsClient relayWsClient = ((Instance != null) ? Instance : GetOrCreate());
		if (relayWsClient == null)
		{
			return false;
		}
		if (relayWsClient.started)
		{
			return relayWsClient.RestartConnect();
		}
		return true;
	}

	private IEnumerator ConnectSequence()
	{
		while (!destroyed)
		{
			List<string> candidates = GetCandidateUrls();
			for (int i = 0; i < candidates.Count; i++)
			{
				if (destroyed)
				{
					yield break;
				}
				string url = candidates[i];
				UnityEngine.Debug.Log($"[WS] 尝试连接中转服务器({i + 1}/{candidates.Count}): {url}");
				bool succeeded = false;
				yield return TryConnectOne(url, (bool ok) =>
				{
					succeeded = ok;
				});
				if (destroyed)
				{
					yield break;
				}
				if (succeeded)
				{
					CurrentServerUrl = url;
					retryRound = 0;
					connectRoutine = null;
					UnityEngine.Debug.Log("[WS] 已连接中转服务器: " + url);
					ConnectSucceeded?.Invoke(url);
					yield break;
				}
				UnityEngine.Debug.LogWarning("[WS] 连接失败: " + url);
			}
			CurrentServerUrl = null;
			retryRound++;
			UnityEngine.Debug.LogWarning($"[WS] 所有中转服务器均连接失败(第{retryRound}/{3}轮): " + string.Join(", ", candidates));
			if (retryRound == 1)
			{
				AllServersFailed?.Invoke(candidates);
			}
			if (retryRound >= 3)
			{
				UnityEngine.Debug.Log($"[WS] 已达启动期重试上限({3})，停止自动连接。" + "需要时用 GM 面板的\"连接编辑器调试(中转服务器)\"重新发起。");
				break;
			}
			float num = Mathf.Min(5f * (float)retryRound, 60f);
			UnityEngine.Debug.Log($"[WS] {num:0}s 后重试连接中转服务器");
			yield return new WaitForSecondsRealtime(num);
		}
		connectRoutine = null;
	}

	private IEnumerator TryConnectOne(string url, Action<bool> onDone)
	{
		CloseSocket();
		bool opened = false;
		bool failed = false;
		WebSocket webSocket = new WebSocket(url);
		webSocket.OnOpen += () =>
		{
			opened = true;
			UnityEngine.Debug.Log("[WS] Connected to server");
			SendRegister();
		};
		webSocket.OnMessage += (byte[] bytes) =>
		{
			string text = Encoding.UTF8.GetString(bytes);
			UnityEngine.Debug.Log("[WS] << " + text);
			HandleServerMessage(text);
		};
		webSocket.OnError += (string err) =>
		{
			if (!opened)
			{
				failed = true;
				UnityEngine.Debug.Log("[WS] 连接未建立(" + url + "): " + err);
			}
			else
			{
				UnityEngine.Debug.LogWarning("[WS] 连接异常: " + err);
			}
		};
		webSocket.OnClose += (WebSocketCloseCode code) =>
		{
			if (!opened)
			{
				failed = true;
			}
			else
			{
				UnityEngine.Debug.Log("[WS] Disconnected: " + code);
				if (!destroyed && !(this == null))
				{
					Channels.Reset();
					CurrentServerUrl = null;
					Invoke("Reconnect", 2f);
				}
			}
		};
		ws = webSocket;
		webSocket.Connect();
		float elapsed = 0f;
		while (!opened && !failed && elapsed < ConnectTimeoutSeconds)
		{
			elapsed += Time.unscaledDeltaTime;
			yield return null;
		}
		if (!opened)
		{
			CloseSocket();
		}
		onDone?.Invoke(opened);
	}

	private void CloseSocket()
	{
		if (ws == null)
		{
			return;
		}
		WebSocket webSocket = ws;
		ws = null;
		try
		{
			webSocket.Close();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning("[WS] 关闭连接异常: " + ex.Message);
		}
	}

	private void InitRemote()
	{
		socketAdapter = new WsSocketAdapter(SendWsText);
		robot = new Robot(socketAdapter);
		socketAdapter.SetRobot(robot);
	}

	private void Reconnect()
	{
		if (!destroyed && !(this == null) && (ws == null || ws.State != WebSocketState.Open))
		{
			retryRound = 0;
			StartConnectSequence();
		}
	}

	private void Update()
	{
		ws?.DispatchMessageQueue();
	}

	private static string GetLocalIPv4()
	{
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					return iPAddress.ToString();
				}
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private static string GetUserName()
	{
		if (!string.IsNullOrEmpty(UserTag))
		{
			return UserTag;
		}
		try
		{
			return Environment.UserName ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private void SendRegister()
	{
		if (IsConnected)
		{
			string userName = GetUserName();
			string deviceName = SystemInfo.deviceName;
			string localIPv = GetLocalIPv4();
			WSMessage wSMessage = new WSMessage
			{
				cmd = "register",
				device_id = SystemInfo.deviceUniqueIdentifier,
				type = "client",
				name = BuildDisplayName(userName, deviceName),
				platform = Application.platform.ToString(),
				user_name = userName,
				machine_name = deviceName,
				device_model = SystemInfo.deviceModel,
				os = SystemInfo.operatingSystem,
				ip = localIPv,
				product_name = Application.productName,
				app_version = Application.version,
				process_id = GetProcessId(),
				launch_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				res_root_rel = ResRootRel
			};
			ws.SendText(JsonUtility.ToJson(wSMessage));
			UnityEngine.Debug.Log("[WS] Registration sent: " + wSMessage.name + " ip=" + localIPv + " pid=" + wSMessage.process_id + " resRoot=" + wSMessage.res_root_rel + " dataRoot=" + DataRoot);
		}
	}

	private static string BuildDisplayName(string user, string machine)
	{
		if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(machine))
		{
			return user + "@" + machine;
		}
		if (!string.IsNullOrEmpty(user))
		{
			return user;
		}
		if (!string.IsNullOrEmpty(machine))
		{
			return machine;
		}
		return Application.productName + "-" + SystemInfo.deviceModel;
	}

	private static string GetProcessId()
	{
		try
		{
			return Process.GetCurrentProcess().Id.ToString();
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private void HandleServerMessage(string jsonStr)
	{
		WSMessage wSMessage = JsonUtility.FromJson<WSMessage>(jsonStr);
		switch (wSMessage.cmd)
		{
		case "req":
			if (!Channels.TryDispatch(wSMessage.payload))
			{
				socketAdapter.OnReceivePayload(wSMessage.payload);
			}
			break;
		case "resp":
			UnityEngine.Debug.Log("[WS] Received resp from " + wSMessage.from + ": " + wSMessage.payload);
			break;
		case "device_list":
			UnityEngine.Debug.Log("[WS] Device list updated");
			break;
		case "upload":
		{
			if (TryResolveSafePath(wSMessage.target_path, out var full))
			{
				string directoryName = Path.GetDirectoryName(full);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				UnityEngine.Debug.Log("[WS] targetPath: " + full);
				File.WriteAllText(full, wSMessage.payload);
			}
			break;
		}
		case "data":
		{
			byte[] raw = Convert.FromBase64String(wSMessage.payload);
			OnPackage(raw);
			break;
		}
		default:
			UnityEngine.Debug.LogWarning("[WS] Unknown cmd: " + wSMessage.cmd);
			break;
		case "heartbeat_ack":
			break;
		}
	}

	private static bool TryResolveSafePath(string rel, out string full)
	{
		full = null;
		if (string.IsNullOrEmpty(rel))
		{
			UnityEngine.Debug.LogError("[WS] 拒绝写入：路径为空");
			return false;
		}
		try
		{
			string fullPath = Path.GetFullPath(DataRoot);
			string fullPath2 = Path.GetFullPath(Path.Combine(fullPath, rel));
			string text = fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			string value = text + directorySeparatorChar;
			if (!fullPath2.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				UnityEngine.Debug.LogError("[WS] 拒绝写入越界路径: rel=" + rel + " -> " + fullPath2 + " (根=" + fullPath + ")");
				return false;
			}
			full = fullPath2;
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[WS] 路径解析失败: rel=" + rel + " err=" + ex.Message);
			return false;
		}
	}

	private void CloseUploadStream()
	{
		if (current == null)
		{
			return;
		}
		try
		{
			current.Close();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning("[WS] 关闭落盘文件流异常: " + ex.Message);
		}
		finally
		{
			current = null;
		}
	}

	public void OnPackage(byte[] raw)
	{
		try
		{
			OnPackageInternal(raw);
		}
		catch (Exception arg)
		{
			UnityEngine.Debug.LogError($"[WS] 处理上传包异常: {arg}");
			CloseUploadStream();
		}
	}

	private void OnPackageInternal(byte[] raw)
	{
		using MemoryStream input = new MemoryStream(raw);
		using BinaryReader binaryReader = new BinaryReader(input);
		binaryReader.ReadUInt32();
		switch (binaryReader.ReadUInt16())
		{
		case 1:
		{
			root = binaryReader.ReadString();
			CloseUploadStream();
			if (!TryResolveSafePath(root, out var full))
			{
				root = null;
				break;
			}
			Directory.CreateDirectory(full);
			UnityEngine.Debug.Log("[WS] Upload begin -> " + full);
			break;
		}
		case 2:
		{
			string path = binaryReader.ReadString();
			string path2 = binaryReader.ReadString();
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			int count = binaryReader.ReadInt32();
			byte[] array = binaryReader.ReadBytes(count);
			if (TryResolveSafePath(Path.Combine(path, path2), out var full2))
			{
				string directoryName = Path.GetDirectoryName(full2);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				if (current == null)
				{
					current = new FileStream(full2, (num == 0) ? FileMode.Create : FileMode.Append);
				}
				current.Write(array, 0, array.Length);
				if (num >= num2 - 1)
				{
					CloseUploadStream();
					UnityEngine.Debug.Log("[WS] Upload file -> " + full2);
				}
			}
			break;
		}
		case 3:
			CloseUploadStream();
			UnityEngine.Debug.Log("Upload finished (root=" + Path.Combine(DataRoot, root ?? string.Empty) + ")");
			break;
		}
	}

	private void SendWsText(string text)
	{
		if (IsConnected)
		{
			ws.SendText(text);
		}
	}

	private void SendResponse(string payload)
	{
		SendWsText(JsonUtility.ToJson(new WSMessage
		{
			cmd = "resp",
			payload = payload
		}));
	}

	private void OnDestroy()
	{
		destroyed = true;
		CancelInvoke();
		if (connectRoutine != null)
		{
			StopCoroutine(connectRoutine);
			connectRoutine = null;
		}
		if (Instance == this)
		{
			Instance = null;
		}
		CloseUploadStream();
		CloseSocket();
	}
}
