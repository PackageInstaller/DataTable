using System;
using System.Collections;
using BProto.V;
using Framework.Helper;
using Framework.Network;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.UI;
using Google.Protobuf;
using HttpProto;
using UnityEngine;
using UnityEngine.Networking;

namespace GameLogic.GameModules.OnlineModule;

public class GameOnlineManager : IDisposable
{
	private class Socket : SocketInstance
	{
		private const int HEADER_LENGTH = 6;

		private const int MSGID_LENGTH = 4;

		private SocketType _type;

		private ISocketMsgTrigger[] _msgPool = new ISocketMsgTrigger[1000];

		private byte[] _receiverBuffer = new byte[200000];

		private int _receivedBytes;

		private Coroutine _pingTask;

		private float _lastReceivePingTime;

		public Socket(SocketType type)
		{
			_type = type;
			OnNetworkFail += Callback_NetworkFail;
			OnBufferReceived += Callback_BufferReceived;
			SubscribeMsg<SC_LOGIN>(Cmd.GateScLogin, Network_Login);
			SubscribeMsg<RelinkPlayerRep>(Cmd.GateScRelinkPlayer, Network_Relink);
		}

		public void Connect(string domain, int port, Action<NetworkConnectResult> resultAction)
		{
			AsyncConnect((NetworkConnectResult result) =>
			{
				switch (result)
				{
				case NetworkConnectResult.Failed:
					RetryConnect(3600, 1f, resultAction);
					return;
				case NetworkConnectResult.Succeed:
					Login();
					break;
				}
				resultAction?.Invoke(NetworkConnectResult.Succeed);
			}, domain, port);
		}

		public void SubscribeMsg<T>(Cmd cmd, SocketMsgResponse<T> response) where T : IMessage, new()
		{
			ISocketMsgTrigger socketMsgTrigger = _msgPool[(int)cmd];
			if (socketMsgTrigger == null)
			{
				socketMsgTrigger = new SocketMsgTrigger<T>(cmd);
				_msgPool[(int)cmd] = socketMsgTrigger;
			}
			socketMsgTrigger.Subscribe(response);
		}

		public void UnsubscribeMsg<T>(Cmd cmd, SocketMsgResponse<T> response) where T : IMessage
		{
			_msgPool[(int)cmd]?.Unsubscribe(response);
		}

		public void SendMsg(Cmd cmd, IMessage body, bool withFlush = false)
		{
			SendMsg((BufferObject bo) =>
			{
				CodedOutputStream codedOutputStream = new CodedOutputStream(bo.Buffer);
				body.WriteTo(codedOutputStream);
				bo.Length = (int)codedOutputStream.Position + 6 + 4;
				bo.Desc = body.Descriptor.Name;
				for (int num = bo.Length - 1; num >= 0; num--)
				{
					bo.Buffer[num + 6 + 4] = bo.Buffer[num];
				}
				short num2 = (short)(bo.Length - 6);
				bo.Buffer[0] = 80;
				bo.Buffer[1] = (byte)((num2 & 0xFF000000u) >> 24);
				bo.Buffer[2] = (byte)((num2 & 0xFF0000) >> 16);
				bo.Buffer[3] = (byte)((num2 & 0xFF00) >> 8);
				bo.Buffer[4] = (byte)(num2 & 0xFF);
				bo.Buffer[5] = _socketFlag;
				bo.Buffer[6] = (byte)((long)((ulong)cmd & 0xFFFFFFFFFF000000uL) >> 24);
				bo.Buffer[7] = (byte)((int)(cmd & (Cmd)0xFF0000) >> 16);
				bo.Buffer[8] = (byte)((int)(cmd & (Cmd)0xFF00) >> 8);
				bo.Buffer[9] = (byte)(cmd & (Cmd)0xFF);
			}, withFlush);
		}

		public new void Update()
		{
			base.Update();
			if (Connected && _pingTask != null && Time.realtimeSinceStartup - _lastReceivePingTime > 60f)
			{
				Disconnect();
			}
		}

		public new void Dispose()
		{
			base.Dispose();
			OnNetworkFail -= Callback_NetworkFail;
			OnBufferReceived -= Callback_BufferReceived;
			UnsubscribeMsg<SC_LOGIN>(Cmd.GateScLogin, Network_Login);
			UnsubscribeMsg<RelinkPlayerRep>(Cmd.GateScRelinkPlayer, Network_Relink);
		}

		private void RetryConnect(int tried, float interval, Action<NetworkConnectResult> resultAction)
		{
			GameMain.RunTask(Task_RetryConnect(tried, interval, (NetworkConnectResult result) =>
			{
				if (result == NetworkConnectResult.Succeed)
				{
					Login();
				}
				resultAction?.Invoke(result);
			}, first: true));
		}

		private void Disconnect()
		{
			Disconnect(null);
			StopPing();
		}

		private void Login()
		{
			MasterPlayer master = Singleton<PlayerManager>.Get().Master;
			if (_socketUserId > 0)
			{
				RelinkPlayerReq body = new RelinkPlayerReq
				{
					UserId = _socketUserId,
					Session = _socketSession
				};
				SendMsg(Cmd.GateCsRelinkPlayer, body, withFlush: true);
			}
			else
			{
				CS_LOGIN body2 = new CS_LOGIN
				{
					UserId = master.UserID,
					SessionId = master.SessionID,
					Token = master.NetToken,
					LineNo = master.LineNumber,
					AntiAddi = Singleton<SDKManager>.Get().AntiAddi
				};
				SendMsg(Cmd.GateCsLogin, body2, withFlush: true);
			}
		}

		private void StartPing()
		{
			_lastReceivePingTime = Time.realtimeSinceStartup;
			if (_pingTask == null)
			{
				_pingTask = GameMain.RunTask(Task_Ping());
			}
		}

		private void StopPing()
		{
			if (_pingTask != null)
			{
				GameMain.StopTask(_pingTask);
				_pingTask = null;
			}
		}

		private void ReceiveMsg(uint cmd, CodedInputStream stream, int length)
		{
			if (_msgPool[cmd] != null)
			{
				_msgPool[cmd].Raise(stream);
			}
		}

		private void ReceivePing()
		{
			_lastReceivePingTime = Time.realtimeSinceStartup;
		}

		private IEnumerator Task_RetryConnect(int tried, float interval, Action<NetworkConnectResult> resultAction, bool first)
		{
			if (tried <= 0)
			{
				resultAction?.Invoke(NetworkConnectResult.Failed);
				yield break;
			}
			if (first)
			{
				yield return new WaitForSecondsRealtime(1f);
			}
			else
			{
				yield return new WaitForSecondsRealtime(interval);
			}
			_receivedBytes = 0;
			AsyncConnect((NetworkConnectResult result) =>
			{
				if (result == NetworkConnectResult.Failed)
				{
					GameMain.RunTask(Task_RetryConnect(--tried, interval, resultAction, first: false));
				}
				else
				{
					resultAction?.Invoke(result);
				}
			}, Domain, Port);
		}

		private IEnumerator Task_Ping()
		{
			while (true)
			{
				yield return new WaitForSecondsRealtime(30f);
				SendMsg((BufferObject bo) =>
				{
					bo.Length = 6;
					bo.Desc = "PING";
					bo.Buffer[0] = 84;
					bo.Buffer[1] = 0;
					bo.Buffer[2] = 0;
					bo.Buffer[3] = 0;
					bo.Buffer[4] = 0;
					bo.Buffer[5] = _socketFlag;
				}, withFlush: false);
			}
		}

		private void Callback_NetworkFail()
		{
			if (!_connecting)
			{
				Debug.LogError($"Socket [{_type}] connect failed: {Domain}:{Port}");
				StopPing();
				RetryConnect(17280, 5f, null);
			}
		}

		private void Callback_BufferReceived(byte[] buffer, int length)
		{
			Buffer.BlockCopy(buffer, 0, _receiverBuffer, _receivedBytes, length);
			_receivedBytes += length;
			int num = 0;
			while (_receivedBytes >= 6)
			{
				int num2 = num;
				if (_receiverBuffer[num] == 80)
				{
					int num3 = _receiverBuffer[num + 1] << 24;
					num3 += _receiverBuffer[num + 2] << 16;
					num3 += _receiverBuffer[num + 3] << 8;
					num3 += _receiverBuffer[num + 4];
					if (_receivedBytes < 6 + num3)
					{
						break;
					}
					try
					{
						uint num4 = (uint)(_receiverBuffer[num + 6] << 24);
						num4 |= (uint)(_receiverBuffer[num + 7] << 16);
						num4 |= (uint)(_receiverBuffer[num + 8] << 8);
						num4 |= _receiverBuffer[num + 9];
						CodedInputStream stream = new CodedInputStream(_receiverBuffer, num + 6 + 4, num3 - 4);
						_receivedBytes -= 6 + num3;
						num += 6 + num3;
						ReceiveMsg(num4, stream, num - num2);
					}
					catch (Exception ex)
					{
						Debug.LogError("Network: handle exception: " + ex.Message + ex.StackTrace);
						break;
					}
				}
				else if (_receiverBuffer[num] == 84)
				{
					_receivedBytes -= 6;
					num += 6;
					ReceivePing();
				}
			}
			if (_receivedBytes > 0)
			{
				Buffer.BlockCopy(_receiverBuffer, num, _receiverBuffer, 0, _receivedBytes);
			}
		}

		private void Network_Login(SC_LOGIN body)
		{
			if (body == null)
			{
				return;
			}
			_socketSession = body.Session;
			_socketUserId = body.UserId;
			if (body.Ret == 1)
			{
				StartPing();
			}
			else if (body.Ret == 1009)
			{
				LoginProcess.TryCreateGateConnect(1f);
			}
			else if (body.Ret == 1011)
			{
				LoginProcess.TryCreateGateConnect(1f);
			}
			else
			{
				if (body.Ret == 1008 || body.Ret == 1010 || body.Ret == 507)
				{
					return;
				}
				if (body.Ret == 1201)
				{
					if (_type == SocketType.Gate)
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
						{
							Name_FloatText.CommonUse,
							Localization.Get("Code_worldBoss_socketError") + "_1"
						});
					}
				}
				else
				{
					Disconnect();
				}
			}
		}

		private void Network_Relink(RelinkPlayerRep body)
		{
			if (body != null)
			{
				if (body.Result == 1)
				{
					_socketSession = body.Session;
					_socketUserId = body.UserId;
					StartPing();
				}
				else
				{
					_socketSession = "-1";
					_socketUserId = -1;
					Login();
				}
			}
		}
	}

	private interface ISocketMsgTrigger
	{
		SocketType Type { get; }

		void Subscribe(Delegate listener);

		void Unsubscribe(Delegate listener);

		void Raise(CodedInputStream stream);
	}

	private class SocketMsgTrigger<T> : ISocketMsgTrigger where T : IMessage, new()
	{
		public SocketType Type { get; }

		private event SocketMsgResponse<T> _response;

		public SocketMsgTrigger(Cmd cmd)
		{
			Type = GetSocketType(cmd);
		}

		public void Subscribe(Delegate listener)
		{
			_response += (SocketMsgResponse<T>)listener;
		}

		public void Unsubscribe(Delegate listener)
		{
			_response -= (SocketMsgResponse<T>)listener;
		}

		public void Raise(CodedInputStream stream)
		{
			T body = new T();
			body.MergeFrom(stream);
			_response?.Invoke(body);
		}
	}

	private static string _socketSession = "-1";

	private static int _socketUserId = -1;

	private static byte _socketFlag = 0;

	private long _apiServerTimeOffset;

	private readonly Socket[] _socketPool = new Socket[1];

	private UnityWebRequest _uwr;

	private int _httpRequestSN;

	private int _currentHttpRequestSNIndex;

	public static float LastEndHttpTime = 0f;

	public bool RetryHttpRequest { get; set; } = true;

	public long ApiServerTimeSec => Misc.GetTimestamp(_apiServerTimeOffset);

	public long ApiServerTimeMs => ApiServerTimeSec * 1000;

	public static SocketType GetSocketType(Cmd cmd)
	{
		return SocketType.Gate;
	}

	public void Dispose()
	{
		Reset();
	}

	public void Reset()
	{
		_httpRequestSN = 0;
		_currentHttpRequestSNIndex = 0;
		for (int i = 0; i < _socketPool.Length; i++)
		{
			_socketPool[i]?.Dispose();
			_socketPool[i] = null;
		}
		if (_uwr != null)
		{
			_uwr.Dispose();
			_uwr = null;
		}
		SessionVarify.Reset();
	}

	public void ConnectSocket(SocketType type, string domain, int port, Action<NetworkConnectResult> resultAction)
	{
		CreateSocket(type)?.Connect(domain, port, resultAction);
	}

	public bool IsSocketConnected(SocketType type)
	{
		return GetSocket(type)?.Connected ?? false;
	}

	public void DestorySocket(SocketType type)
	{
		SocketInstance socketInstance = _socketPool[(int)type];
		if (socketInstance != null)
		{
			socketInstance.Dispose();
			_socketPool[(int)type] = null;
		}
	}

	public void UpdateSockets()
	{
		for (int i = 0; i < _socketPool.Length; i++)
		{
			_socketPool[i]?.Update();
		}
	}

	public void SubscribeMsg<T>(SocketType type, Cmd cmd, SocketMsgResponse<T> response) where T : IMessage, new()
	{
		CreateSocket(type)?.SubscribeMsg(cmd, response);
	}

	public void SubscribeMsg<T>(Cmd cmd, SocketMsgResponse<T> response) where T : IMessage, new()
	{
		SubscribeMsg(GetSocketType(cmd), cmd, response);
	}

	public void UnsubscribeMsg<T>(SocketType type, Cmd cmd, SocketMsgResponse<T> response) where T : IMessage
	{
		GetSocket(type)?.UnsubscribeMsg(cmd, response);
	}

	public void UnsubscribeMsg<T>(Cmd cmd, SocketMsgResponse<T> response) where T : IMessage
	{
		UnsubscribeMsg(GetSocketType(cmd), cmd, response);
	}

	public void SendMsg(Cmd cmd, IMessage body, bool withFlush = false)
	{
		SocketType socketType = GetSocketType(cmd);
		Socket socket = GetSocket(socketType);
		if (socket != null && socket.Connected)
		{
			socket.SendMsg(cmd, body, withFlush);
		}
	}

	public void UniRequest<T>(string fullUrl, HttpResponse<T> response, params object[] formArgs) where T : Proto_Base, new()
	{
		T proto = new T
		{
			Param_FormFuncArgs = formArgs,
			Param_Url = fullUrl,
			Param_FullUrl = fullUrl
		};
		GameMain.RunTask(Task_Request(proto, response, null));
	}

	public void ApiRequest<T>(string url, HttpResponse<T> response, params object[] formArgs) where T : Proto_Base, new()
	{
		T proto = new T
		{
			Param_FormFuncArgs = formArgs,
			Param_Url = url,
			Param_FullUrl = MonoSingleton<VGMain>.Get().Ip + url
		};
		GameMain.RunTask(Task_Request(proto, response, ApiServerErrorHandler.HandleResultError));
	}

	public void DirRequest<T>(string url, HttpResponse<T> response, params object[] formArgs) where T : Proto_Base, new()
	{
		T proto = new T
		{
			Param_FormFuncArgs = formArgs,
			Param_Url = url,
			Param_FullUrl = MonoSingleton<VGMain>.Get().Env.dirDomain + url
		};
		GameMain.RunTask(Task_Request(proto, response, null));
	}

	public void NoticeEditorRequest<T>(string url, HttpResponse<T> response, params object[] formArgs) where T : Proto_Base, new()
	{
		if (MonoSingleton<NoticeSettingMainMgr>.Valid())
		{
			string dir = MonoSingleton<NoticeSettingMainMgr>.Get().Dir;
			if (!string.IsNullOrEmpty(dir))
			{
				T proto = new T
				{
					Param_FormFuncArgs = formArgs,
					Param_Url = url,
					Param_FullUrl = dir + url
				};
				GameMain.RunTask(Task_Request(proto, response, null));
			}
			else
			{
				Debug.LogError("Notice dir path is null");
			}
		}
	}

	private GameOnlineManager()
	{
	}

	private Socket CreateSocket(SocketType type)
	{
		Socket socket = _socketPool[(int)type];
		if (socket == null)
		{
			socket = new Socket(type);
			_socketPool[(int)type] = socket;
		}
		return socket;
	}

	private Socket GetSocket(SocketType type)
	{
		if ((int)type >= _socketPool.Length)
		{
			return null;
		}
		return _socketPool[(int)type];
	}

	private UnityWebRequest CreateUWR<T>(T proto, long seqKey) where T : Proto_Base
	{
		VGMain vGMain = MonoSingleton<VGMain>.Get();
		long apiServerTimeSec = ApiServerTimeSec;
		WWWForm wWWForm = proto.GetFrom();
		wWWForm.AddField("sep", seqKey.ToString());
		wWWForm.AddField("ts", apiServerTimeSec.ToString());
		string strToEncrypt = proto.Param_Url + apiServerTimeSec + "Eg*OPV20mJ&GwFx^";
		strToEncrypt = Misc.Md5Sum(strToEncrypt);
		wWWForm.AddField("cs", strToEncrypt.Substring(0, 5));
		wWWForm.AddField("ver", vGMain.Version.httpProtoVer);
		string bundleVersion = Singleton<AssetsManager>.Get().GetBundleVersion();
		wWWForm.AddField("bver", bundleVersion);
		wWWForm.AddField("mkt", 2);
		return UnityWebRequest.Post(proto.Param_FullUrl, wWWForm);
	}

	private IEnumerator Task_Request<T>(T proto, HttpResponse<T> response, Action<Proto_Base> errorHandler) where T : Proto_Base
	{
		proto.SeqNumberIndex = ++_httpRequestSN;
		while (_uwr != null || proto.SeqNumberIndex != _currentHttpRequestSNIndex + 1)
		{
			yield return null;
		}
		_currentHttpRequestSNIndex = proto.SeqNumberIndex;
		long seqKey = ApiServerTimeMs + _currentHttpRequestSNIndex;
		int retry = 0;
		do
		{
			_uwr = CreateUWR(proto, seqKey);
			_uwr.useHttpContinue = false;
			Singleton<SignalManager>.Get().Find<Signal_Net__HttpRequest>()?.Invoke(proto.Param_FullUrl, proto.NeedWaitNet);
			float sendtime = Time.realtimeSinceStartup;
			yield return _uwr.SendWebRequest();
			if (!_uwr.url.IsNullOrEmpty() && _uwr.url.ToLower().Contains("end"))
			{
				LastEndHttpTime = Mathf.Round((Time.realtimeSinceStartup - sendtime) * 1000f) / 1000f;
			}
			if (_uwr.result == UnityWebRequest.Result.ConnectionError || _uwr.result == UnityWebRequest.Result.ProtocolError || string.IsNullOrEmpty(_uwr.downloadHandler.text))
			{
				Singleton<SignalManager>.Get().Find<Signal_Net__HttpResponse>()?.Invoke(proto.RESULT == 1, proto.Param_FullUrl, proto.NeedWaitNet);
				Debug.LogError($"Request Error ({retry}): {_uwr.result} : {_uwr.error} : {proto.Param_FullUrl}|{proto.FormJsonString}");
				bool flag = RetryHttpRequest;
				if (!proto.Param_FullUrl.IsNullOrEmpty() && proto.Param_FullUrl.Contains("/acesdk/upload"))
				{
					flag = false;
				}
				if (flag)
				{
					if (retry++ > 0)
					{
						if (proto.Param_Url.Contains("/get/servers") && MonoSingleton<ChannelSDKBridge>.Valid())
						{
							MonoSingleton<ChannelSDKBridge>.Get().InitCrash(0);
						}
						yield return GameMain.RunTask(ApiServerErrorHandler.HandleNetworkError("FloatText__serverNotResponse"));
					}
				}
				else
				{
					response(proto, _uwr.error);
					retry = -1;
				}
			}
			else
			{
				string text = _uwr.downloadHandler.text;
				JsonUtility.FromJsonOverwrite(text, proto);
				if (proto.RESULT != 1)
				{
					errorHandler?.Invoke(proto);
					if (MonoSingleton<UIMgr>.Valid())
					{
						UI_CommonTip uI = MonoSingleton<UIMgr>.Get().GetUI<UI_CommonTip>(Name_UI.UI_CommonTip);
						if (uI != null && uI.uiLabel_uinfo != null)
						{
							uI.uiLabel_uinfo.text = GLMisc.GetPlayerSomeId();
						}
						else
						{
							UI_ServerErrorTip uI2 = MonoSingleton<UIMgr>.Get().GetUI<UI_ServerErrorTip>(Name_UI.UI_ServerErrorTip);
							if (uI2 != null && uI2.uiLabel_uinfo != null)
							{
								uI2.uiLabel_uinfo.text = GLMisc.GetPlayerSomeId();
							}
						}
					}
				}
				if (proto.CURRENT_TIME != 0L)
				{
					_apiServerTimeOffset = Misc.GetTimeOffset(proto.CURRENT_TIME);
					Singleton<CrossDayUpdateManager>.Get().UpdateTime(proto.CURRENT_TIME);
				}
				try
				{
					response(proto, text);
					retry = -1;
				}
				catch (Exception ex)
				{
					Debug.LogError("API Runtime exception: " + ex.Message + "\n" + ex.StackTrace);
				}
				Singleton<SignalManager>.Get().Find<Signal_Net__HttpResponse>()?.Invoke(proto.RESULT == 1, proto.Param_FullUrl, proto.NeedWaitNet);
				if (retry != -1)
				{
					yield return GameMain.RunTask(ApiServerErrorHandler.HandleApiRuntimeError(Name_FloatText.ApiRuntimeError));
				}
			}
			_uwr?.Dispose();
		}
		while (retry != -1);
		_uwr = null;
	}
}
