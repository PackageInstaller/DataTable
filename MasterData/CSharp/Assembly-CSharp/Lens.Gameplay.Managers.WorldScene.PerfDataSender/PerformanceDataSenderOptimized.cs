using System;
using System.Buffers;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using AzurEngine.Streaming.Utils;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.WorldScene.PerfDataSender;

public class PerformanceDataSenderOptimized : MonoBehaviour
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

	private int frameCounter1;

	private int frameCounter2;

	private int frameCounter3;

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

	private Dictionary<string, byte> shortKeys = new Dictionary<string, byte>
	{
		{ "SetPass Calls Count", 1 },
		{ "Total Batches Count", 2 },
		{ "Draw Calls Count", 3 },
		{ "Triangles Count", 4 },
		{ "Vertices Count", 5 },
		{ "Mesh Count", 6 },
		{ "Material Count", 7 },
		{ "Texture Count", 8 },
		{ "System Total Used Memory", 30 },
		{ "System Used Memory", 31 },
		{ "Total Reserved Memory", 32 },
		{ "Total Used Memory", 33 },
		{ "GC Reserved Memory", 34 },
		{ "GC Used Memory", 35 },
		{ "Gfx Reserved Memory", 36 },
		{ "Gfx Used Memory", 37 },
		{ "Physics Used Memory", 38 },
		{ "Profiler Used Memory", 39 },
		{ "Profiler Reserved Memory", 40 },
		{ "Mesh Memory", 41 },
		{ "Material Memory", 42 },
		{ "Texture Memory", 43 },
		{ "AnimationClip Memory", 44 },
		{ "Main Thread", 60 },
		{ "Render Thread", 61 },
		{ "PlayerLoop", 62 },
		{ "Render Pipeline", 63 },
		{ "Inl_UniversalRenderTotal", 64 },
		{ "Profiler.CollectEditorStats", 65 }
	};

	private float timeFix = 1000000f;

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
		if (!isListening)
		{
			return;
		}
		frameCounter1++;
		if (frameCounter1 >= 29)
		{
			frameCounter1 = 0;
			if (HasConnectedClients())
			{
				SendData1();
			}
		}
		frameCounter2++;
		if (frameCounter2 >= 10)
		{
			frameCounter2 = 0;
			if (HasConnectedClients())
			{
				SendData2();
			}
		}
		frameCounter3++;
		if (frameCounter3 >= 19)
		{
			frameCounter3 = 0;
			if (HasConnectedClients())
			{
				SendData3();
			}
		}
	}

	private void SendData1()
	{
		try
		{
			if (sendRenderingPerformanceData)
			{
				SendPerformanceData();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Send data error: " + ex.Message);
		}
	}

	private void SendData2()
	{
		try
		{
			if (sendCPUPerformanceData)
			{
				SendCPUPerformanceData();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Send data error: " + ex.Message);
		}
	}

	private void SendData3()
	{
		try
		{
			if (sendMemoryData)
			{
				SendMemoryData();
				SendAssetMemoryData();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Send data error: " + ex.Message);
		}
	}

	private void SendPerformanceData()
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(1024);
		int num = 0;
		try
		{
			num += WriteString(array, num, "Counter");
			num += WriteString(array, num, LoaderConfigs.CurSceneName);
			num += WriteRecorderData(array, num, setPassCallsRecorder, "SetPass Calls Count");
			num += WriteRecorderData(array, num, totalBatchesRecorder, "Total Batches Count");
			num += WriteRecorderData(array, num, drawCallsRecorder, "Draw Calls Count");
			num += WriteRecorderData(array, num, trianglesRecorder, "Triangles Count");
			num += WriteRecorderData(array, num, verticesRecorder, "Vertices Count");
			num += WriteRecorderData(array, num, meshCountRecorder, "Mesh Count");
			num += WriteRecorderData(array, num, matCountRecorder, "Material Count");
			num += WriteRecorderData(array, num, texCountRecorder, "Texture Count");
			SendWebSocketBinaryData(array, num);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private void SendCPUPerformanceData()
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(100);
		int num = 0;
		try
		{
			num += WriteString(array, num, "CpuTime");
			num += WriteString(array, num, LoaderConfigs.CurSceneName);
			num += WriteRecorderData(array, num, mainThreadTimeRecorder, "Main Thread", timeFix);
			num += WriteRecorderData(array, num, renderThreadTimeRecorder, "Render Thread", timeFix);
			num += WriteRecorderData(array, num, playerLoopRecorder, "PlayerLoop", timeFix);
			num += WriteRecorderData(array, num, pipelineRecorder, "Render Pipeline", timeFix);
			num += WriteRecorderData(array, num, renderPipelineRecorder, "Inl_UniversalRenderTotal", timeFix);
			num += WriteRecorderData(array, num, profilerRecorder, "Profiler.CollectEditorStats", timeFix);
			SendWebSocketBinaryData(array, num);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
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
		byte[] array = ArrayPool<byte>.Shared.Rent(100);
		int num = 0;
		try
		{
			num += WriteString(array, num, " Memory");
			num += WriteString(array, num, LoaderConfigs.CurSceneName);
			num += WriteRecorderData(array, num, SystemTotalUsedMemory, "System Total Used Memory", 1048576f);
			num += WriteRecorderData(array, num, SystemUsedMemory, "System Used Memory", 1048576f);
			num += WriteRecorderData(array, num, totalReservedRecorder, "Total Reserved Memory", 1048576f);
			num += WriteRecorderData(array, num, totalUsedRecorder, "Total Used Memory", 1048576f);
			num += WriteRecorderData(array, num, gcMemoryRecorder, "GC Reserved Memory", 1048576f);
			num += WriteRecorderData(array, num, gcUsedMemoryRecorder, "GC Used Memory", 1048576f);
			num += WriteRecorderData(array, num, GfxReservedMemoryRecorder, "Gfx Reserved Memory", 1048576f);
			num += WriteRecorderData(array, num, GfxUsedMemoryRecorder, "Gfx Used Memory", 1048576f);
			num += WriteRecorderData(array, num, PhysicsUsedMemoryRecorder, "Physics Used Memory", 1048576f);
			num += WriteRecorderData(array, num, profilerUsedMemRecorder, "Profiler Used Memory", 1048576f);
			num += WriteRecorderData(array, num, profilerReservedMemRecorder, "Profiler Reserved Memory", 1048576f);
			SendWebSocketBinaryData(array, num);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private void SendAssetMemoryData()
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(100);
		int num = 0;
		try
		{
			num += WriteString(array, num, "mem_Assets");
			num += WriteString(array, num, LoaderConfigs.CurSceneName);
			num += WriteRecorderData(array, num, meshMemRecorder, "Mesh Memory", 1048576f);
			num += WriteRecorderData(array, num, matMemRecorder, "Material Memory", 1048576f);
			num += WriteRecorderData(array, num, texMemRecorder, "Texture Memory", 1048576f);
			num += WriteRecorderData(array, num, AnimationClipMemoryRecorder, "AnimationClip Memory", 1048576f);
			SendWebSocketBinaryData(array, num);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private int WriteRecorderData(byte[] buffer, int offset, ProfilerRecorder recorder, string key, float divisor = 1f)
	{
		if (recorder.Valid && shortKeys.TryGetValue(key, out var value))
		{
			buffer[offset] = value;
			float value2 = (float)Math.Round((float)recorder.LastValue / divisor, 2);
			BitConverter.TryWriteBytes(new Span<byte>(buffer, offset + 1, 4), value2);
			return 5;
		}
		return 0;
	}

	private int WriteString(byte[] buffer, int offset, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			buffer[offset] = 0;
			return 1;
		}
		int byteCount = Encoding.UTF8.GetByteCount(str);
		Span<byte> span = ((byteCount > 256) ? ((Span<byte>)new byte[byteCount]) : stackalloc byte[byteCount]);
		Span<byte> bytes = span;
		Encoding.UTF8.GetBytes(str, bytes);
		buffer[offset] = (byte)byteCount;
		bytes.CopyTo(new Span<byte>(buffer, offset + 1, byteCount));
		return 1 + byteCount;
	}

	private void SendWebSocketBinaryData(byte[] payload, int payloadLength)
	{
		if (payloadLength == 0)
		{
			return;
		}
		int num = 2;
		if (payloadLength > 65535)
		{
			num += 8;
		}
		else if (payloadLength > 125)
		{
			num += 2;
		}
		int num2 = num + payloadLength;
		byte[] array = ArrayPool<byte>.Shared.Rent(num2);
		try
		{
			array[0] = 130;
			if (payloadLength <= 125)
			{
				array[1] = (byte)payloadLength;
			}
			else if (payloadLength <= 65535)
			{
				array[1] = 126;
				array[2] = (byte)(payloadLength >> 8);
				array[3] = (byte)(payloadLength & 0xFF);
			}
			else
			{
				array[1] = 127;
				for (int i = 0; i < 8; i++)
				{
					array[2 + i] = (byte)((ulong)payloadLength >> 8 * (7 - i));
				}
			}
			Buffer.BlockCopy(payload, 0, array, num, payloadLength);
			lock (connectedClients)
			{
				foreach (WebSocketClient connectedClient in connectedClients)
				{
					connectedClient.Stream.Write(array, 0, num2);
					connectedClient.Stream.Flush();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Send binary data error: " + ex.Message);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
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
