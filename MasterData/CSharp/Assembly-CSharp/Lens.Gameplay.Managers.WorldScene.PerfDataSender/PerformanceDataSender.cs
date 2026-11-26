using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.WorldScene.PerfDataSender;

public class PerformanceDataSender : MonoBehaviour
{
	private class WebSocketClient
	{
		public TcpClient TcpClient { get; set; }

		public NetworkStream Stream { get; set; }

		public bool IsHandshakeComplete { get; set; }

		public DateTime LastPingTime { get; set; }
	}

	[Header("连接设置")]
	[SerializeField]
	private string serverIP = "127.0.0.1";

	[SerializeField]
	private int serverPort = 8080;

	[SerializeField]
	private bool autoConnect = true;

	[Header("发送设置")]
	[SerializeField]
	private int sendInterval = 10;

	[FormerlySerializedAs("sendPerformanceData")]
	[SerializeField]
	private bool sendRenderingPerformanceData = true;

	[SerializeField]
	private bool sendCPUPerformanceData = true;

	[SerializeField]
	private bool sendMemoryData = true;

	private TcpListener tcpListener;

	private List<WebSocketClient> connectedClients = new List<WebSocketClient>();

	private Thread listenerThread;

	private bool isListening;

	private int frameCounter;

	private StringBuilder dataBuffer = new StringBuilder(256);

	public string currentSegmentName = "";

	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder totalBatchesRecorder;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder trianglesRecorder;

	private ProfilerRecorder verticesRecorder;

	private ProfilerRecorder meshCountRecorder;

	private ProfilerRecorder matCountRecorder;

	private ProfilerRecorder texCountRecorder;

	private ProfilerRecorder SystemTotalUsedMemory;

	private ProfilerRecorder SystemUsedMemory;

	private ProfilerRecorder totalReservedRecorder;

	private ProfilerRecorder totalUsedRecorder;

	private ProfilerRecorder gcMemoryRecorder;

	private ProfilerRecorder gcUsedMemoryRecorder;

	private ProfilerRecorder GfxReservedMemoryRecorder;

	private ProfilerRecorder GfxUsedMemoryRecorder;

	private ProfilerRecorder PhysicsUsedMemoryRecorder;

	private ProfilerRecorder profilerUsedMemRecorder;

	private ProfilerRecorder profilerReservedMemRecorder;

	private ProfilerRecorder meshMemRecorder;

	private ProfilerRecorder matMemRecorder;

	private ProfilerRecorder texMemRecorder;

	private ProfilerRecorder AnimationClipMemoryRecorder;

	private ProfilerRecorder mainThreadTimeRecorder;

	private ProfilerRecorder renderThreadTimeRecorder;

	private ProfilerRecorder playerLoopRecorder;

	private ProfilerRecorder pipelineRecorder;

	private ProfilerRecorder renderPipelineRecorder;

	private ProfilerRecorder profilerRecorder;

	private Dictionary<string, string> shortKeys = new Dictionary<string, string>
	{
		{ "SetPass Calls Count", "1" },
		{ "Total Batches Count", "2" },
		{ "Draw Calls Count", "3" },
		{ "Triangles Count", "4" },
		{ "Vertices Count", "5" },
		{ "Mesh Count", "6" },
		{ "Material Count", "7" },
		{ "Texture Count", "8" },
		{ "System Total Used Memory", "9" },
		{ "System Used Memory", "10" },
		{ "Total Reserved Memory", "11" },
		{ "Total Used Memory", "12" },
		{ "GC Reserved Memory", "13" },
		{ "GC Used Memory", "14" },
		{ "Gfx Reserved Memory", "15" },
		{ "Gfx Used Memory", "16" },
		{ "Physics Used Memory", "17" },
		{ "Profiler Used Memory", "18" },
		{ "Profiler Reserved Memory", "19" },
		{ "Mesh Memory", "20" },
		{ "Material Memory", "21" },
		{ "Texture Memory", "22" },
		{ "AnimationClip Memory", "23" },
		{ "Main Thread", "30" },
		{ "Render Thread", "31" },
		{ "PlayerLoop", "32" },
		{ "Render Pipeline", "33" },
		{ "Inl_UniversalRenderTotal", "34" },
		{ "Profiler.CollectEditorStats", "35" }
	};

	private void Start()
	{
		if (autoConnect)
		{
			StartServer();
		}
		InitializeSamplers();
	}

	private void InitializeSamplers()
	{
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
		totalBatchesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Total Batches Count");
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
		trianglesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
		meshCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Mesh Count");
		matCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Material Count");
		texCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Texture Count");
		SystemTotalUsedMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Total Used Memory");
		SystemUsedMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
		totalReservedRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Reserved Memory");
		totalUsedRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");
		gcMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved Memory");
		gcUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Used Memory");
		GfxReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx Reserved Memory");
		GfxUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx Used Memory");
		PhysicsUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Physics Used Memory");
		profilerUsedMemRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Profiler Used Memory");
		profilerReservedMemRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Profiler Reserved Memory");
		meshMemRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Mesh Memory");
		matMemRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Material Memory");
		texMemRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Texture Memory");
		AnimationClipMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "AnimationClip Memory");
		mainThreadTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 30);
		renderThreadTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Thread", 30);
		playerLoopRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "PlayerLoop", 30);
		pipelineRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Pipeline", 30);
		renderPipelineRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Inl_UniversalRenderTotal", 30);
		profilerRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Profiler.CollectEditorStats", 30);
	}

	public void StartServer()
	{
		if (!isListening)
		{
			isListening = true;
			listenerThread = new Thread(ListenForClients);
			listenerThread.Start();
			Debug.Log($"WebSocket server started on ws://{serverIP}:{serverPort}");
		}
	}

	public void StopServer()
	{
		isListening = false;
		lock (connectedClients)
		{
			foreach (WebSocketClient connectedClient in connectedClients)
			{
				try
				{
					connectedClient.Stream?.Close();
					connectedClient.TcpClient?.Close();
				}
				catch
				{
				}
			}
			connectedClients.Clear();
		}
		tcpListener?.Stop();
		listenerThread?.Join(1000);
	}

	private void ListenForClients()
	{
		try
		{
			tcpListener = new TcpListener(IPAddress.Parse(serverIP), serverPort);
			tcpListener.Start();
			while (isListening)
			{
				if (tcpListener.Pending())
				{
					TcpClient tcpClient = tcpListener.AcceptTcpClient();
					new Thread(() =>
					{
						HandleClient(tcpClient);
					}).Start();
				}
				Thread.Sleep(100);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Server error: " + ex.Message);
		}
	}

	private void HandleClient(TcpClient tcpClient)
	{
		WebSocketClient webSocketClient = new WebSocketClient
		{
			TcpClient = tcpClient,
			Stream = tcpClient.GetStream(),
			IsHandshakeComplete = false,
			LastPingTime = DateTime.Now
		};
		try
		{
			if (PerformWebSocketHandshake(webSocketClient))
			{
				lock (connectedClients)
				{
					connectedClients.Add(webSocketClient);
				}
				Debug.Log("WebSocket client connected!");
				byte[] array = new byte[1024];
				while (webSocketClient.TcpClient.Connected && isListening && (!webSocketClient.Stream.DataAvailable || webSocketClient.Stream.Read(array, 0, array.Length) <= 0 || (array[0] & 0xF) != 8))
				{
					Thread.Sleep(100);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Client handling error: " + ex.Message);
		}
		finally
		{
			lock (connectedClients)
			{
				connectedClients.Remove(webSocketClient);
			}
			webSocketClient.Stream?.Close();
			webSocketClient.TcpClient?.Close();
			Debug.Log("WebSocket client disconnected");
		}
	}

	private bool PerformWebSocketHandshake(WebSocketClient client)
	{
		try
		{
			byte[] array = new byte[1024];
			int count = client.Stream.Read(array, 0, array.Length);
			string text = Encoding.UTF8.GetString(array, 0, count);
			if (!text.Contains("Upgrade: websocket"))
			{
				return false;
			}
			string s = Regex.Match(text, "Sec-WebSocket-Key: (.*)").Groups.get_Item(1).Value.Trim() + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
			string text2 = Convert.ToBase64String(SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(s)));
			string s2 = "HTTP/1.1 101 Switching Protocols\r\nConnection: Upgrade\r\nUpgrade: websocket\r\nSec-WebSocket-Accept: " + text2 + "\r\n\r\n";
			byte[] bytes = Encoding.UTF8.GetBytes(s2);
			client.Stream.Write(bytes, 0, bytes.Length);
			client.Stream.Flush();
			client.IsHandshakeComplete = true;
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("Handshake error: " + ex.Message);
			return false;
		}
	}

	private void Update()
	{
		frameCounter++;
		if (frameCounter >= sendInterval)
		{
			frameCounter = 0;
			if (HasConnectedClients())
			{
				SendData();
			}
		}
	}

	private void SendData()
	{
		try
		{
			if (sendRenderingPerformanceData)
			{
				SendPerformanceData();
			}
			if (sendCPUPerformanceData)
			{
				SendCPUPerformanceData();
			}
			if (sendMemoryData)
			{
				SendMemoryData();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Send data error: " + ex.Message);
		}
	}

	private void SendPerformanceData()
	{
		dataBuffer.Clear();
		dataBuffer.AppendLine("type:performance");
		if (setPassCallsRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:N0}", shortKeys.get_Item("SetPass Calls Count"), setPassCallsRecorder.LastValue));
		}
		if (totalBatchesRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:N0}", shortKeys.get_Item("Total Batches Count"), totalBatchesRecorder.LastValue));
		}
		if (drawCallsRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:N0}", shortKeys.get_Item("Draw Calls Count"), drawCallsRecorder.LastValue));
		}
		if (trianglesRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F0}", shortKeys.get_Item("Triangles Count"), trianglesRecorder.LastValue));
		}
		if (verticesRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F0}", shortKeys.get_Item("Vertices Count"), verticesRecorder.LastValue));
		}
		if (meshCountRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F0}", shortKeys.get_Item("Mesh Count"), meshCountRecorder.LastValue));
		}
		if (matCountRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F0}", shortKeys.get_Item("Material Count"), matCountRecorder.LastValue));
		}
		if (texCountRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F0}", shortKeys.get_Item("Texture Count"), texCountRecorder.LastValue));
		}
		dataBuffer.AppendLine("name:新芽山谷");
		dataBuffer.AppendLine();
		SendWebSocketData(dataBuffer.ToString());
	}

	private void SendCPUPerformanceData()
	{
		dataBuffer.Clear();
		dataBuffer.AppendLine("type:CpuTime");
		if (mainThreadTimeRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:N2}", shortKeys.get_Item("Main Thread"), GetRecorderFrameAverage(mainThreadTimeRecorder) * 1E-06));
		}
		if (playerLoopRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:N2}", shortKeys.get_Item("PlayerLoop"), GetRecorderFrameAverage(playerLoopRecorder) * 1E-06));
		}
		if (renderPipelineRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:N2}", shortKeys.get_Item("Inl_UniversalRenderTotal"), GetRecorderFrameAverage(renderPipelineRecorder) * 1E-06));
		}
		if (profilerRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:N2}", shortKeys.get_Item("Profiler.CollectEditorStats"), GetRecorderFrameAverage(profilerRecorder) * 1E-06));
		}
		if (!string.IsNullOrEmpty(currentSegmentName))
		{
			dataBuffer.AppendLine("name:" + currentSegmentName);
		}
		dataBuffer.AppendLine("name:新芽山谷");
		dataBuffer.AppendLine();
		SendWebSocketData(dataBuffer.ToString());
	}

	private unsafe static double GetRecorderFrameAverage(ProfilerRecorder recorder)
	{
		if (recorder.Capacity == 0)
		{
			return 0.0;
		}
		double num = 0.0;
		ProfilerRecorderSample* ptr = stackalloc ProfilerRecorderSample[recorder.Capacity];
		recorder.CopyTo(ptr, recorder.Capacity);
		for (int i = 0; i < recorder.Capacity; i++)
		{
			num += (double)ptr[i].Value;
		}
		return num / (double)recorder.Capacity;
	}

	private void SendMemoryData()
	{
		dataBuffer.Clear();
		int num = 1048576;
		dataBuffer.AppendLine("type:mem");
		long num2 = Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576;
		dataBuffer.AppendLine($"textures:{num2}");
		long num3 = Profiler.GetTotalReservedMemoryLong() / num;
		long num4 = Profiler.GetTotalUnusedReservedMemoryLong() / num;
		long num5 = Profiler.GetTotalAllocatedMemoryLong() / num;
		dataBuffer.AppendLine($"AllRsv:{num3}");
		dataBuffer.AppendLine($"AllUnusedRsv:{num4}");
		dataBuffer.AppendLine($"AllAlloc:{num5}");
		if (SystemTotalUsedMemory.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("System Total Used Memory"), SystemTotalUsedMemory.LastValue / num));
		}
		if (SystemUsedMemory.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("System Used Memory"), SystemUsedMemory.LastValue / num));
		}
		if (totalReservedRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Total Reserved Memory"), totalReservedRecorder.LastValue / num));
		}
		if (totalUsedRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Total Used Memory"), totalReservedRecorder.LastValue / num));
		}
		if (gcMemoryRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("GC Reserved Memory"), gcMemoryRecorder.LastValue / num));
		}
		if (gcUsedMemoryRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("GC Used Memory"), gcUsedMemoryRecorder.LastValue / num));
		}
		if (GfxReservedMemoryRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Gfx Reserved Memory"), GfxReservedMemoryRecorder.LastValue / num));
		}
		if (GfxUsedMemoryRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Gfx Used Memory"), GfxUsedMemoryRecorder.LastValue / num));
		}
		if (PhysicsUsedMemoryRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Physics Used Memory"), PhysicsUsedMemoryRecorder.LastValue / num));
		}
		if (profilerReservedMemRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Profiler Used Memory"), profilerReservedMemRecorder.LastValue / num));
		}
		if (profilerUsedMemRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Profiler Reserved Memory"), profilerUsedMemRecorder.LastValue / num));
		}
		if (meshMemRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F2}", shortKeys.get_Item("Mesh Memory"), meshMemRecorder.LastValue / num));
		}
		if (matMemRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}:{1:F2}", shortKeys.get_Item("Material Memory"), matMemRecorder.LastValue / num));
		}
		if (texMemRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("Texture Memory"), texMemRecorder.LastValue / num));
		}
		if (AnimationClipMemoryRecorder.Valid)
		{
			dataBuffer.AppendLine(string.Format("{0}: {1:F2}", shortKeys.get_Item("AnimationClip Memory"), AnimationClipMemoryRecorder.LastValue / num));
		}
		if (!string.IsNullOrEmpty(currentSegmentName))
		{
			dataBuffer.AppendLine("name:" + currentSegmentName);
		}
		dataBuffer.AppendLine("name:新芽山谷");
		dataBuffer.AppendLine();
		SendWebSocketData(dataBuffer.ToString());
	}

	private void SendWebSocketData(string data)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		List<byte> list = new List<byte>();
		list.Add(129);
		if (bytes.Length <= 125)
		{
			list.Add((byte)bytes.Length);
		}
		else if (bytes.Length <= 65535)
		{
			list.Add(126);
			list.Add((byte)(bytes.Length >> 8));
			list.Add((byte)(bytes.Length & 0xFF));
		}
		else
		{
			list.Add(127);
			for (int num = 7; num >= 0; num--)
			{
				list.Add((byte)(bytes.Length >> num * 8));
			}
		}
		list.AddRange(bytes);
		byte[] array = list.ToArray();
		lock (connectedClients)
		{
			for (int num2 = connectedClients.Count - 1; num2 >= 0; num2--)
			{
				WebSocketClient webSocketClient = connectedClients.get_Item(num2);
				try
				{
					if (webSocketClient.TcpClient.Connected && webSocketClient.IsHandshakeComplete)
					{
						webSocketClient.Stream.Write(array, 0, array.Length);
						webSocketClient.Stream.Flush();
					}
					else
					{
						connectedClients.RemoveAt(num2);
					}
				}
				catch
				{
					connectedClients.RemoveAt(num2);
				}
			}
		}
	}

	private float GetGPUTime()
	{
		return UnityEngine.Random.Range(8f, 12f);
	}

	private long GetMeshMemory()
	{
		long num = 0L;
		MeshFilter[] array = UnityEngine.Object.FindObjectsOfType<MeshFilter>();
		foreach (MeshFilter meshFilter in array)
		{
			if (meshFilter.sharedMesh != null)
			{
				num += Profiler.GetRuntimeMemorySizeLong(meshFilter.sharedMesh);
			}
		}
		return num;
	}

	private bool HasConnectedClients()
	{
		lock (connectedClients)
		{
			return connectedClients.Count > 0;
		}
	}

	public void SetSegmentName(string name)
	{
		currentSegmentName = name;
	}

	public void ClearSegmentName()
	{
		currentSegmentName = "";
	}

	public void SendCustomData(string type, Dictionary<string, float> data, string segmentName = null)
	{
		if (!HasConnectedClients())
		{
			return;
		}
		dataBuffer.Clear();
		dataBuffer.AppendLine("type:" + type);
		foreach (KeyValuePair<string, float> datum in data)
		{
			dataBuffer.AppendLine($"{datum.Key}:{datum.Value:F2}");
		}
		if (!string.IsNullOrEmpty(segmentName))
		{
			dataBuffer.AppendLine("name:" + segmentName);
		}
		dataBuffer.AppendLine();
		SendWebSocketData(dataBuffer.ToString());
	}

	private void OnDestroy()
	{
		StopServer();
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			StopServer();
		}
		else if (autoConnect)
		{
			StartServer();
		}
	}
}
