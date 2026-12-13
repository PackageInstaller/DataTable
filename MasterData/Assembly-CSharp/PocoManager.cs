using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Poco;
using TcpServer;
using UnityEngine;

public class PocoManager : MonoBehaviour
{
	private class RPC : Attribute
	{
	}

	public const int versionCode = 6;

	public int port = 5001;

	private bool mRunning;

	public AsyncTcpServer server;

	public PocoListenersBase pocoListenersBase;

	private RPCParser rpc;

	private SimpleProtocolFilter prot;

	private UnityDumper dumper = new UnityDumper();

	private ConcurrentDictionary<string, TcpClientState> inbox = new ConcurrentDictionary<string, TcpClientState>();

	private VRSupport vr_support = new VRSupport();

	private Dictionary<string, long> debugProfilingData = new Dictionary<string, long>
	{
		{ "dump", 0L },
		{ "screenshot", 0L },
		{ "handleRpcRequest", 0L },
		{ "packRpcResponse", 0L },
		{ "sendRpcResponse", 0L }
	};

	public event Action<string> MessageReceived;

	private void Awake()
	{
		Application.runInBackground = true;
		UnityEngine.Object.DontDestroyOnLoad(this);
		prot = new SimpleProtocolFilter();
		rpc = new RPCParser();
		rpc.addRpcMethod("isVRSupported", vr_support.isVRSupported);
		rpc.addRpcMethod("hasMovementFinished", vr_support.IsQueueEmpty);
		rpc.addRpcMethod("RotateObject", vr_support.RotateObject);
		rpc.addRpcMethod("ObjectLookAt", vr_support.ObjectLookAt);
		rpc.addRpcMethod("Screenshot", Screenshot);
		rpc.addRpcMethod("GetScreenSize", GetScreenSize);
		rpc.addRpcMethod("Dump", Dump);
		rpc.addRpcMethod("GetDebugProfilingData", GetDebugProfilingData);
		rpc.addRpcMethod("SetText", SetText);
		rpc.addRpcMethod("SendMessage", SendMessage);
		rpc.addRpcMethod("GetSDKVersion", GetSDKVersion);
		if (pocoListenersBase != null)
		{
			PocoListenerUtils.SubscribePocoListeners(rpc, pocoListenersBase);
		}
		mRunning = true;
		for (int i = 0; i < 5; i++)
		{
			server = new AsyncTcpServer(port + i);
			server.Encoding = Encoding.UTF8;
			server.ClientConnected += server_ClientConnected;
			server.ClientDisconnected += server_ClientDisconnected;
			server.DatagramReceived += server_Received;
			try
			{
				server.Start();
				UnityEngine.Debug.Log($"Tcp server started and listening at {server.Port}");
			}
			catch (SocketException message)
			{
				UnityEngine.Debug.Log($"Tcp server bind to port {server.Port} Failed!");
				UnityEngine.Debug.Log("--- Failed Trace Begin ---");
				UnityEngine.Debug.LogError(message);
				UnityEngine.Debug.Log("--- Failed Trace End ---");
				server = null;
				continue;
			}
			break;
		}
		if (server == null)
		{
			UnityEngine.Debug.LogError($"Unable to find an unused port from {port} to {port + 5}");
		}
		vr_support.ClearCommands();
	}

	private static void server_ClientConnected(object _1, TcpClientConnectedEventArgs _1)
	{
		UnityEngine.Debug.Log($"TCP client {_1.TcpClient.Client.RemoteEndPoint.ToString()} has connected.");
	}

	private static void server_ClientDisconnected(object _1, TcpClientDisconnectedEventArgs _1)
	{
		UnityEngine.Debug.Log($"TCP client {_1.TcpClient.Client.RemoteEndPoint.ToString()} has disconnected.");
	}

	private void server_Received(object _1, TcpDatagramReceivedEventArgs<byte[]> _1)
	{
		UnityEngine.Debug.Log($"Client : {_1.Client.TcpClient.Client.RemoteEndPoint.ToString()} --> {_1.Datagram.Length}");
		TcpClientState internalClient = _1.Client;
		string text = internalClient.TcpClient.Client.RemoteEndPoint.ToString();
		inbox.AddOrUpdate(text, internalClient, delegate
		{
			return internalClient;
		});
	}

	[RPC]
	private object Dump(List<object> _1)
	{
		bool flag = true;
		if (_1.Count > 0)
		{
			flag = (bool)_1.get_Item(0);
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Dictionary<string, object> result = dumper.dumpHierarchy(flag);
		debugProfilingData.set_Item("dump", stopwatch.ElapsedMilliseconds);
		return result;
	}

	[RPC]
	private object Screenshot(List<object> _1)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false);
		texture2D.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
		texture2D.Apply(updateMipmaps: false);
		string text = Convert.ToBase64String(texture2D.EncodeToJPG(80));
		debugProfilingData.set_Item("screenshot", stopwatch.ElapsedMilliseconds);
		return new object[2] { text, "jpg" };
	}

	[RPC]
	private object GetScreenSize(List<object> _1)
	{
		return new float[2]
		{
			Screen.width,
			Screen.height
		};
	}

	public void stopListening()
	{
		mRunning = false;
		server?.Stop();
	}

	[RPC]
	private object GetDebugProfilingData(List<object> _1)
	{
		return debugProfilingData;
	}

	[RPC]
	private object SetText(List<object> _1)
	{
		int num = Convert.ToInt32(_1.get_Item(0));
		string text = _1.get_Item(1) as string;
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject gameObject in array)
		{
			if (gameObject.GetInstanceID() == num)
			{
				return UnityNode.SetText(gameObject, text);
			}
		}
		return false;
	}

	[RPC]
	private object SendMessage(List<object> _1)
	{
		if (MessageReceived == null)
		{
			return false;
		}
		string obj = _1.get_Item(0) as string;
		MessageReceived(obj);
		return true;
	}

	[RPC]
	private object GetSDKVersion(List<object> _1)
	{
		return 6;
	}

	private void Update()
	{
		foreach (TcpClientState client in inbox.Values)
		{
			client.Prot.swap_msgs().ForEach((string text2) =>
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				string text = rpc.HandleMessage(text2);
				long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
				byte[] array = prot.pack(text);
				long elapsedMilliseconds3 = stopwatch.ElapsedMilliseconds;
				server.Send(client.TcpClient, array);
				_ = stopwatch.ElapsedMilliseconds;
				debugProfilingData.set_Item("handleRpcRequest", elapsedMilliseconds2 - elapsedMilliseconds);
				debugProfilingData.set_Item("packRpcResponse", elapsedMilliseconds3 - elapsedMilliseconds2);
				string text3 = client.TcpClient.Client.RemoteEndPoint.ToString();
				inbox.TryRemove(text3, out var _);
			});
		}
		vr_support.PeekCommand();
	}

	private void OnApplicationQuit()
	{
		stopListening();
	}

	private void OnDestroy()
	{
		stopListening();
	}
}
