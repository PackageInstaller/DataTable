using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UPRProfiler.Common;
using UPRProfiler.OverdrawMonitor;
using Unity.Collections;
using UnityEngine;
using UnityWebSocket;

namespace UPRProfiler;

public static class NetworkServer
{
	private static readonly byte[] MagicTag = new byte[8] { 26, 8, 110, 123, 187, 39, 7, 0 };

	private static Queue<UPRMessage> m_sampleQueue = new Queue<UPRMessage>(256);

	private static NetworkStream ns;

	private static BinaryWriter bw;

	private static BinaryReader br;

	public static bool screenFlag = false;

	public static bool isConnected = false;

	public static bool enableScreenShot = false;

	public static bool enableGPUProfiler = false;

	public static bool sendDeviceInfo = false;

	private static TcpClient m_client = null;

	private static string host = "0.0.0.0";

	private static Thread m_sendThread;

	private static Thread m_receiveThread;

	private static int screenShotFrequency = 1;

	private static int listenPort = 56000;

	private static byte[] dataType = new byte[2];

	private static JPGEncoder jpegEncoder;

	private static WebSocket _socket;

	private static bool keepListen = true;

	private static bool keepreceive = true;

	private static bool keepsend = true;

	private static TcpListener _tcpListener;

	private static readonly byte[] OverdrawScreenshotMagicTag = new byte[8] { 6, 52, 4, 197, 214, 65, 19, 36 };

	public static void ConnectTcpPort(int port)
	{
		listenPort = GetAvailablePort(port, 100, "tcp");
		new Thread(StartListening).Start();
	}

	private static void WebSocket(int port)
	{
		try
		{
			string text = WebGLSetting.GetInstance().BuildUrl;
			if (string.IsNullOrEmpty(text))
			{
				text = "127.0.0.1";
			}
			_socket = new WebSocket($"ws://{text}:{port}");
			_socket.OnOpen += Socket_OnOpen;
			_socket.OnClose += Socket_OnClose;
			_socket.OnMessage += Socket_OnMessage;
			_socket.OnError += Socket_OnError;
			_socket.ConnectAsync();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private static void StartListening()
	{
		if (m_client != null)
		{
			return;
		}
		keepListen = true;
		_tcpListener = new TcpListener(IPAddress.Parse(host), listenPort);
		_tcpListener.Start();
		while (keepListen)
		{
			try
			{
				m_client = _tcpListener.AcceptTcpClient();
				if (m_client != null)
				{
					m_client.Client.SendTimeout = 30000;
					ns = m_client.GetStream();
					bw = new BinaryWriter(ns);
					br = new BinaryReader(ns);
					if (m_sendThread == null)
					{
						m_sendThread = new Thread(DoSendMessage);
						m_sendThread.Priority = System.Threading.ThreadPriority.Highest;
						m_sendThread.Start();
					}
					if (m_receiveThread == null)
					{
						m_receiveThread = new Thread(DoReceiveMessage);
						m_receiveThread.Priority = System.Threading.ThreadPriority.Lowest;
						m_receiveThread.Start();
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Log("Listening error:" + ex);
				Close();
			}
			Thread.Sleep(1000);
		}
	}

	public static void Close()
	{
		try
		{
			isConnected = false;
			enableScreenShot = false;
			keepreceive = false;
			enableGPUProfiler = false;
			UPROverdrawMonitor.Enabled = false;
			UPRCameraOverdrawMonitor.EnableOverdrawScreenshot = false;
			int num = 0;
			while (m_sampleQueue.Count > 0 && num < 3)
			{
				Debug.LogError("wait " + m_sampleQueue.Count);
				Thread.Sleep(1000);
				num++;
			}
			lock (m_sampleQueue)
			{
				m_sampleQueue.Clear();
				keepsend = false;
			}
			if (m_client != null)
			{
				if (m_client.Connected)
				{
					m_client.Close();
				}
				m_client = null;
			}
			m_receiveThread = null;
			m_sendThread = null;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public static void Quit()
	{
		keepListen = false;
		if (_tcpListener != null)
		{
			_tcpListener.Stop();
			_tcpListener = null;
		}
		Close();
	}

	private static void SaveAbortThread(Thread thread)
	{
		try
		{
			thread.Abort();
		}
		catch (Exception)
		{
		}
	}

	public static void SendMessage(UPRMessage sample)
	{
		if (m_client == null && _socket == null)
		{
			return;
		}
		lock (m_sampleQueue)
		{
			m_sampleQueue.Enqueue(sample);
		}
	}

	public static void SendMessage(byte[] rawBytes, int type, int width, int height)
	{
		UPRMessage uPRMessage = new UPRMessage
		{
			rawBytes = rawBytes,
			type = type,
			width = width,
			height = height
		};
		if (m_client == null)
		{
			return;
		}
		lock (m_sampleQueue)
		{
			m_sampleQueue.Enqueue(uPRMessage);
		}
	}

	public static void SendMessage(NativeArray<byte> nativeRawBytes, int type, int width, int height)
	{
		if (m_client == null)
		{
			return;
		}
		UPRMessage uPRMessage = new UPRMessage
		{
			nativeRawBytes = nativeRawBytes,
			type = type,
			width = width,
			height = height
		};
		lock (m_sampleQueue)
		{
			m_sampleQueue.Enqueue(uPRMessage);
		}
	}

	public static void SendOverdrawScreenshot(byte[] jpgBytes, string cameraName)
	{
		if (m_client == null)
		{
			return;
		}
		UPRMessage uPRMessage = new UPRMessage
		{
			rawBytes = jpgBytes,
			type = 4,
			cameraName = cameraName
		};
		lock (m_sampleQueue)
		{
			m_sampleQueue.Enqueue(uPRMessage);
		}
	}

	private static int GetAvailablePort(int beginPort, int maxIter, string type)
	{
		int result = beginPort;
		for (int i = beginPort; i < beginPort + maxIter; i++)
		{
			IPEndPoint localEP = new IPEndPoint(IPAddress.Any, i);
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			try
			{
				socket.Bind(localEP);
				socket.Close();
				result = i;
			}
			catch (SocketException)
			{
				Debug.LogError("Port not available " + i);
				continue;
			}
			break;
		}
		return result;
	}

	private static void DoSendMessage()
	{
		keepsend = true;
		while (keepsend)
		{
			try
			{
				if (m_sendThread == null)
				{
					Debug.Log("<color=#ff0000>Package m_sendThread null</color>");
					break;
				}
				if (m_sampleQueue.Count > 0)
				{
					while (m_sampleQueue.Count > 0 && ns.CanWrite)
					{
						UPRMessage uPRMessage = null;
						lock (m_sampleQueue)
						{
							uPRMessage = m_sampleQueue.Dequeue();
						}
						switch (uPRMessage.type)
						{
						case 0:
							try
							{
								jpegEncoder.doNativeEncoding(uPRMessage.nativeRawBytes, uPRMessage.width, uPRMessage.height);
								byte[] bytes = jpegEncoder.GetBytes();
								screenFlag = false;
								PackAndSend(bytes, 0);
							}
							catch (Exception message)
							{
								enableScreenShot = false;
								Debug.Log(message);
							}
							break;
						case 1:
							PackAndSend(uPRMessage.rawBytes, 1);
							break;
						case 2:
							PackAndSend(uPRMessage.rawBytes, 2);
							break;
						case 3:
							PackAndSend(uPRMessage.rawBytes, 3);
							break;
						case 4:
							PackAndSendOverdrawScreenshot(uPRMessage.rawBytes, Encoding.UTF8.GetBytes(uPRMessage.cameraName));
							break;
						case 5:
							PackAndSend(uPRMessage.rawBytes, 5);
							break;
						case 6:
							PackAndSend(uPRMessage.rawBytes, 6);
							break;
						}
					}
				}
				Thread.Sleep(100);
			}
			catch (ThreadAbortException message2)
			{
				Debug.Log(message2);
			}
			catch (Exception message3)
			{
				Debug.Log(message3);
				Close();
			}
		}
	}

	private static void DoReceiveMessage()
	{
		keepreceive = true;
		while (keepreceive)
		{
			try
			{
				if (m_receiveThread == null)
				{
					Debug.Log("<color=#ff0000>Package m_receiveThread null</color>");
					break;
				}
				if (ns.CanRead && ns.DataAvailable && !DealReceivedMessage(ParseMessage(br)))
				{
					break;
				}
			}
			catch (Exception message)
			{
				Debug.Log(message);
			}
			Thread.Sleep(1000);
		}
	}

	private static string ParseMessage(BinaryReader binaryReader)
	{
		int num = 0;
		string result = "";
		while (num < MagicTag.Length)
		{
			byte b = binaryReader.ReadByte();
			num = ((b != MagicTag[num]) ? ((b == MagicTag[0]) ? 1 : 0) : (num + 1));
		}
		try
		{
			int count = br.ReadInt32();
			byte[] bytes = br.ReadBytes(count);
			result = Encoding.UTF8.GetString(bytes, 0, count);
		}
		catch (Exception ex)
		{
			Debug.Log("ParseMessage Error " + ex);
		}
		return result;
	}

	private static void PackAndSend(byte[] bytes, int type)
	{
		bw.Write(MagicTag);
		dataType[1] = (byte)((type >> 8) & 0xFF);
		dataType[0] = (byte)(type & 0xFF);
		bw.Write(dataType);
		byte[] bytes2 = BitConverter.GetBytes(bytes.Length);
		bw.Write(bytes2);
		bw.Write(bytes);
	}

	private static void PackAndSendOverdrawScreenshot(byte[] bytes, byte[] cameraNameBytes)
	{
		bw.Write(MagicTag);
		dataType[1] = 0;
		dataType[0] = 0;
		bw.Write(dataType);
		byte[] bytes2 = BitConverter.GetBytes(12 + cameraNameBytes.Length + bytes.Length);
		bw.Write(bytes2);
		bw.Write(OverdrawScreenshotMagicTag);
		byte[] bytes3 = BitConverter.GetBytes(cameraNameBytes.Length);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes3);
		}
		bw.Write(bytes3);
		bw.Write(cameraNameBytes);
		bw.Write(bytes);
	}

	private static void PackAndSendWebGL(byte[] bytes, int type)
	{
		if (_socket != null)
		{
			_socket.SendAsync(MagicTag);
			dataType[1] = (byte)((type >> 8) & 0xFF);
			dataType[0] = (byte)(type & 0xFF);
			_socket.SendAsync(dataType);
			byte[] bytes2 = BitConverter.GetBytes(bytes.Length);
			_socket.SendAsync(bytes2);
			_socket.SendAsync(bytes);
		}
	}

	private static bool DealReceivedMessage(string msg)
	{
		if (msg.Contains("Start Sending Message"))
		{
			isConnected = true;
			UPROpen.onStartPackageProfiling();
			sendDeviceInfo = false;
		}
		else
		{
			if (msg.Contains("Stop Sending Message") && isConnected)
			{
				UPROpen.onStopPackageProfiling();
				SendMessage(new UPRMessage
				{
					type = 7
				});
				Close();
				return false;
			}
			if (msg.Contains("Screen"))
			{
				string[] array = msg.Split(':');
				if (array.Length == 3)
				{
					enableScreenShot = Convert.ToBoolean(array[1]);
					screenShotFrequency = ((Convert.ToInt32(array[2]) > 3) ? Convert.ToInt32(array[2]) : 3);
					InnerPackageS.waitOneSeconds = new WaitForSeconds(screenShotFrequency);
					jpegEncoder = new JPGEncoder(20f);
				}
			}
			else if (msg.Contains("OverdrawMonitor"))
			{
				string[] array2 = msg.Split(':');
				if (array2.Length == 4 && Convert.ToBoolean(array2[1]))
				{
					UPRCameraOverdrawMonitor.MonitorFrequency = ((Convert.ToInt32(array2[2]) < 30) ? 30 : Convert.ToInt32(array2[2]));
					UPROverdrawMonitor.Cleaned = false;
					UPROverdrawMonitor.NotSupportedFlagSent = false;
					UPRCameraOverdrawMonitor.EnableOverdrawScreenshot = Convert.ToBoolean(array2[3]);
					UPROverdrawMonitor.Enabled = true;
				}
			}
			else if (msg.Contains("GpuProfileEnabled"))
			{
				string[] array3 = msg.Split(':');
				if (array3.Length == 2)
				{
					enableGPUProfiler = Convert.ToBoolean(array3[1]);
				}
			}
		}
		return true;
	}

	private static void Socket_OnOpen(object sender, OpenEventArgs e)
	{
	}

	private static void Socket_OnMessage(object sender, MessageEventArgs e)
	{
		if (e.IsBinary)
		{
			DealReceivedMessage(Encoding.UTF8.GetString(e.RawData, 0, e.RawData.Length));
		}
		else if (e.IsText)
		{
			DealReceivedMessage(e.Data);
		}
	}

	private static void Socket_OnClose(object sender, CloseEventArgs e)
	{
		Close();
	}

	private static void Socket_OnError(object sender, ErrorEventArgs e)
	{
	}
}
