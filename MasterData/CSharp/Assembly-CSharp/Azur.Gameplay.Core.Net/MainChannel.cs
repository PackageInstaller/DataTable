using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Core.Net;

public class MainChannel : ChannelBase
{
	private const uint InitialKcpConv = 1u;

	private readonly EventAdapter<EGameConnectStatus> m_GameConnectEventAdapter = EventAdapter<EGameConnectStatus>.CreateInstance();

	private readonly EventAdapter<EGameNetEvent> m_GameNetStatusAdapter = EventAdapter<EGameNetEvent>.CreateInstance();

	private uint m_SeqNo;

	private uint m_KcpConv = 1u;

	private GateEcdhHandshake m_gateHandshake;

	private readonly Queue<NetMsgData> m_ClientMsgCacheList = new Queue<NetMsgData>(8);

	private readonly Queue<NetMsgData> m_ClientMsgPending = new Queue<NetMsgData>(0);

	private static readonly ushort m_LoginMsgId = 5001;

	private static readonly ushort m_KcpHandshakeMsgId = 1001;

	private static readonly ushort m_MailClaimAllMsgId = 5908;

	private readonly HashSet<ushort> m_CacheMsgWhite = new HashSet<ushort> { m_KcpHandshakeMsgId, m_LoginMsgId, 503 };

	public override string Name => "Main";

	public EGameConnectStatus GameConnectStatus { get; private set; }

	public uint NtfSeq { get; private set; }

	public override void Initialize(object param = null)
	{
		m_MsgDispatcher = new NetMessage();
		InitListeners();
		InitPlugins();
	}

	private void InitPlugins()
	{
		AddPlugin(new ParallelTaskPlugin());
		AddPlugin(new StatisticalPlugin());
		AddPlugin(new MainHeartPlugin(1f, NetManager.TcpSocketTimeout));
		AddPlugin(new ReconnectPlugin(TDGameTable.GetDataByDefaultInt("RECONNECT_TIMES", 1)));
		AddPlugin(new NetMsgMaskPlugin(NetManager.TcpSocketTimeout));
	}

	private void InitListeners()
	{
		m_MsgDispatcher.AddListener(5014, GameEnterTokenHandle);
		m_MsgDispatcher.AddListener(5011, GameEnterCallbackHandle);
		m_MsgDispatcher.AddListener(5015, GameEnterReconnectHandle);
	}

	public override void Dispose()
	{
		m_MsgDispatcher.RemoveListener(5014, GameEnterTokenHandle);
		m_MsgDispatcher.RemoveListener(5011, GameEnterCallbackHandle);
		m_MsgDispatcher.RemoveListener(5015, GameEnterReconnectHandle);
		base.Dispose();
		ClearClientCache(clearAll: true);
		m_KcpConv = 1u;
	}

	public void ResetKcpConv()
	{
		m_KcpConv = 1u;
	}

	private void GameEnterTokenHandle(int errorCode, object msgData)
	{
		if (errorCode != 0)
		{
			return;
		}
		SCEnterGameToken sCEnterGameToken = (SCEnterGameToken)msgData;
		byte[] array = sCEnterGameToken.rc4Key;
		try
		{
			if (sCEnterGameToken.crytype == 1)
			{
				if (m_gateHandshake == null)
				{
					throw new InvalidDataException("Gate ECDH Token arrived without a hello.");
				}
				array = m_gateHandshake.DeriveKey(sCEnterGameToken.cryptoVersion, sCEnterGameToken.serverPublicKey);
				if (array == null)
				{
					return;
				}
			}
			else
			{
				m_gateHandshake?.ReleasePrivateKey();
			}
		}
		catch (Exception error)
		{
			FailGateHandshake(error);
			return;
		}
		try
		{
			if (Socket is TcpSocket tcpSocket)
			{
				tcpSocket.ChangeEncryptKey(array, sCEnterGameToken.crytype);
			}
			else if (Socket is SslTcpSocket sslTcpSocket)
			{
				sslTcpSocket.ChangeEncryptKey(array, sCEnterGameToken.crytype);
			}
			else if (Socket is KcpSocket kcpSocket)
			{
				kcpSocket.ChangeEncryptKey(array, sCEnterGameToken.crytype);
			}
		}
		finally
		{
			if (sCEnterGameToken.crytype == 1)
			{
				Array.Clear(array, 0, array.Length);
			}
		}
		if (sCEnterGameToken.crytype != 1 && sCEnterGameToken.rc4Key != null)
		{
			_ = sCEnterGameToken.rc4Key.LongLength;
		}
	}

	private void GameEnterCallbackHandle(int errorCode, object msgData)
	{
		uint crcDelay = 0u;
		if (errorCode == 0)
		{
			crcDelay = ((SCEnterGameCallbackStart)msgData).crcRandIndex;
		}
		if (Socket is TcpSocket tcpSocket)
		{
			tcpSocket.crcDelay = crcDelay;
		}
		else if (Socket is SslTcpSocket sslTcpSocket)
		{
			sslTcpSocket.crcDelay = crcDelay;
		}
		else if (Socket is KcpSocket kcpSocket)
		{
			kcpSocket.crcDelay = crcDelay;
		}
	}

	private void GameEnterReconnectHandle(int errorCode, object msgData)
	{
		if (errorCode <= 0 && msgData is SCEnterGameType { enterType: var enterType })
		{
			if (enterType == 2)
			{
				SetGameConnectStatus(EGameConnectStatus.StartReconnect);
				SetGameConnectStatus(EGameConnectStatus.StartSimpleReconnect);
				SetGameConnectStatus(EGameConnectStatus.Reconnecting, dispatch: false);
			}
			if (enterType == 3)
			{
				SetGameConnectStatus(EGameConnectStatus.StartReconnect);
				SetGameConnectStatus(EGameConnectStatus.StartFullReconnect);
				FullClientReconnect();
			}
			_ = 1;
		}
	}

	private void ClearGateHandshake()
	{
		m_gateHandshake?.ReleasePrivateKey();
		m_gateHandshake = null;
	}

	private void FailGateHandshake(Exception error)
	{
		MJLog.LogError("Gate ECDH handshake failed: {0}", error, ELogModule.Net);
		Disconnect();
		OnConnectBreak();
	}

	public override void Disconnect(bool isBreak = false)
	{
		ClearGateHandshake();
		base.Disconnect(isBreak);
	}

	protected override void OnConnectBreak()
	{
		ClearGateHandshake();
		base.OnConnectBreak();
	}

	public override void DisposeSocket()
	{
		ClearGateHandshake();
		base.DisposeSocket();
		ClearClientCache(clearAll: true);
		m_SeqNo = 0u;
		NetManager.ClearNetMask();
		if (GameConnectStatus == EGameConnectStatus.Reconnecting)
		{
			SetGameConnectStatus(EGameConnectStatus.ReconnectFailure);
		}
		SetGameConnectStatus(EGameConnectStatus.None);
	}

	public override void Reconnect()
	{
		if (Socket == null)
		{
			return;
		}
		Disconnect();
		if (NetManager.EnableKcp)
		{
			ResetKcpConv();
			if (Socket is KcpSocket kcpSocket)
			{
				kcpSocket.SetConv(m_KcpConv);
			}
		}
		Socket.Connect();
	}

	public override void Send(INetMsg msg)
	{
		if (!(msg is NetMsgData netMsgData))
		{
			return;
		}
		if (netMsgData.msgId == m_MailClaimAllMsgId && (GameConnectStatus != EGameConnectStatus.InGame || Socket == null || !Socket.IsConnect))
		{
			netMsgData.callback?.Invoke(ClientProtocal.ClientCallBackErrorCode, null);
			NetMsgData.Return(netMsgData);
			return;
		}
		if (GameConnectStatus == EGameConnectStatus.None && (Socket == null || !Socket.IsConnect))
		{
			netMsgData.callback?.Invoke(ClientProtocal.ClientCallBackErrorCode, null);
			NetMsgData.Return(netMsgData);
			return;
		}
		if (netMsgData.seqNo == 0)
		{
			m_SeqNo++;
			netMsgData.seqNo = m_SeqNo;
		}
		netMsgData.pushSeq = NtfSeq;
		if (!CheckMsgSend(netMsgData))
		{
			_ = NetManager.IsOpenLog;
			if (!m_CacheMsgWhite.Contains(netMsgData.msgId))
			{
				m_ClientMsgPending.Enqueue(netMsgData);
			}
			return;
		}
		if (netMsgData.msgId == m_LoginMsgId && netMsgData.protoData is CSEnterGame cSEnterGame)
		{
			try
			{
				if (m_gateHandshake == null)
				{
					m_gateHandshake = new GateEcdhHandshake();
				}
				if (m_gateHandshake.IsPending)
				{
					cSEnterGame.cryptoVersion = 3u;
					cSEnterGame.clientPublicKey = (byte[])m_gateHandshake.ClientPublicKey.Clone();
				}
				else
				{
					cSEnterGame.ResetCryptoVersion();
					cSEnterGame.ResetClientPublicKey();
				}
			}
			catch (Exception error)
			{
				NetMsgData.Return(netMsgData);
				FailGateHandshake(error);
				return;
			}
		}
		if (ClientProtocal.ClientProtocalMap.ContainsKey((CSProtoIDType)netMsgData.msgId))
		{
			if (netMsgData.callback != null)
			{
				m_MsgDispatcher.AddListenerOnce(netMsgData, netMsgData.callback);
			}
		}
		else
		{
			netMsgData.isMask = false;
		}
		if (netMsgData.protoData == null && netMsgData.bytes == null)
		{
			netMsgData.bytes = ChannelBase.s_DefaultBytes;
		}
		AddCache(netMsgData);
		_ = NetManager.IsOpenLog;
		base.Send(netMsgData);
	}

	private bool CheckMsgSend(NetMsgData data)
	{
		if (data.msgId != m_LoginMsgId && data.msgId != m_KcpHandshakeMsgId)
		{
			return GameConnectStatus == EGameConnectStatus.InGame;
		}
		return true;
	}

	protected override BaseSocket CreateSocket(string ipOrHost, int port)
	{
		BaseSocket baseSocket;
		if (!NetManager.EnableKcp)
		{
			baseSocket = ((!NetManager.EnableSsl) ? ((BaseSocket)new TcpSocket(ipOrHost, port)) : ((BaseSocket)new SslTcpSocket(ipOrHost, port, NetManager.SkipSslCertificateValidation)));
		}
		else
		{
			KcpSocketOptions options = NetManager.CreateKcpSocketOptions();
			baseSocket = new KcpSocket(ipOrHost, port, m_KcpConv, options);
		}
		Translator translator = new Translator(NetChannel.Main);
		baseSocket.SetTranslator(translator);
		BaseSocket baseSocket2 = baseSocket;
		baseSocket2.sendedHandler = (Action<INetMsg, byte[], int, int>)Delegate.Combine(baseSocket2.sendedHandler, new Action<INetMsg, byte[], int, int>(OnSocketMsgFinish));
		return baseSocket;
	}

	public uint GetKcpConv()
	{
		if (Socket is KcpSocket kcpSocket)
		{
			return kcpSocket.GetConv();
		}
		return m_KcpConv;
	}

	public bool SwitchKcpConvSilently(uint conv, ulong? signature)
	{
		if (!NetManager.EnableKcp)
		{
			return false;
		}
		uint conv2 = (m_KcpConv = ((conv == 0) ? 1u : conv));
		if (Socket is KcpSocket kcpSocket)
		{
			return kcpSocket.SwitchConvSilently(conv2, signature);
		}
		return true;
	}

	protected override void OnReceiveMsg(INetMsg msg)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (msg is NetMsgData netMsgData)
		{
			if (netMsgData.seqNo != 0 && !m_CacheMsgWhite.Contains(netMsgData.msgId))
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				Enumerator<NetMsgData> enumerator = m_ClientMsgCacheList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						NetMsgData current = enumerator.Current;
						num++;
						if (current.seqNo != 0)
						{
							num3 = netMsgData.seqNo.CompareTo(current.seqNo);
							if (num3 == 0 && netMsgData.msgId == current.msgId)
							{
								num2 = num;
							}
							if (num3 <= 0)
							{
								break;
							}
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
				if (num2 == 0 && num3 > 0)
				{
					MJLog.LogError("回包 proto:{0} seqNo:{1} 找不到对应的缓存包", netMsgData.msgId, netMsgData.seqNo, ELogModule.Net);
				}
				NetMsgData obj = default;
				while (num2-- > 0 && m_ClientMsgCacheList.TryPeek(ref obj))
				{
					m_ClientMsgCacheList.Dequeue();
					NetMsgData.Return(obj);
				}
			}
			NtfSeq = netMsgData.pushSeq;
		}
		base.OnReceiveMsg(msg);
	}

	public void ClearClientCache(bool clearAll)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		m_ClientMsgCacheList.Clear();
		if (clearAll)
		{
			m_ClientMsgPending.Clear();
		}
		else
		{
			Enumerator<NetMsgData> enumerator = m_ClientMsgPending.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.seqNo = 0u;
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		m_MsgDispatcher.ClearOnceListeners();
		GetPlugin<NetLuaPlugin>(ENetPluginType.Lua)?.ClearOnceListeners();
	}

	private void FullClientReconnect()
	{
		m_SeqNo = 0u;
		int count = m_ClientMsgPending.Count;
		NetMsgData netMsgData = default;
		while (count-- > 0)
		{
			if (m_ClientMsgPending.TryDequeue(ref netMsgData))
			{
				if (netMsgData == null)
				{
					return;
				}
				NetMsgData netMsgData2 = netMsgData;
				netMsgData2.callback?.Invoke(ClientProtocal.ClientCallBackErrorCode, null);
				NetMsgData.Return(netMsgData2);
			}
		}
		m_ClientMsgPending.Clear();
	}

	private void AddCache(NetMsgData data)
	{
		m_ClientMsgCacheList.Enqueue(data);
	}

	public int ResendMsg(uint seqNo)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (m_ClientMsgCacheList.Count > 0)
		{
			bool flag = false;
			Enumerator<NetMsgData> enumerator;
			if (seqNo != 0)
			{
				enumerator = m_ClientMsgCacheList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.seqNo == seqNo)
						{
							flag = true;
							break;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			bool flag2 = !flag;
			enumerator = m_ClientMsgCacheList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					NetMsgData current = enumerator.Current;
					if (flag2)
					{
						if (!m_CacheMsgWhite.Contains(current.msgId) && current.msgId != m_MailClaimAllMsgId)
						{
							num++;
							base.Send(current);
						}
					}
					else if (current.seqNo == seqNo)
					{
						flag2 = true;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		int count = m_ClientMsgPending.Count;
		int result = m_ClientMsgCacheList.Count + count;
		NetMsgData msg = default;
		while (count-- > 0)
		{
			if (m_ClientMsgPending.TryDequeue(ref msg))
			{
				Send(msg);
			}
		}
		return result;
	}

	public void OnEnterGame(int errorCode, object msgData)
	{
		SCEnterGame sCEnterGame = msgData as SCEnterGame;
		if (sCEnterGame.reconnect)
		{
			GetPlugin<ReconnectPlugin>(ENetPluginType.Reconnect).OnEnterGame(errorCode, sCEnterGame.data != null, sCEnterGame.reqSeq);
		}
		else if (errorCode == 0)
		{
			SetGameConnectStatus(EGameConnectStatus.InGame);
			ResendMsg(0u);
		}
	}

	public void RegisterGameConnectEvent(EGameConnectStatus eventEnum, IEventDispatcher<EGameConnectStatus>.Listener listener)
	{
		m_GameConnectEventAdapter.RegisterEvent(eventEnum, listener);
	}

	public void UnregisterGameConnectEvent(EGameConnectStatus eventEnum, IEventDispatcher<EGameConnectStatus>.Listener listener)
	{
		m_GameConnectEventAdapter.UnregisterEvent(eventEnum, listener);
	}

	public void RegisterGameNetStateEvent(EGameNetEvent eventEnum, IEventDispatcher<EGameNetEvent>.Listener listener)
	{
		m_GameNetStatusAdapter.RegisterEvent(eventEnum, listener);
	}

	public void UnregisterGameNetStateEvent(EGameNetEvent eventEnum, IEventDispatcher<EGameNetEvent>.Listener listener)
	{
		m_GameNetStatusAdapter.UnregisterEvent(eventEnum, listener);
	}

	public void SetGameConnectStatus(EGameConnectStatus eventEnum, bool dispatch = true)
	{
		if (GameConnectStatus == eventEnum)
		{
			return;
		}
		_ = GameConnectStatus;
		GameConnectStatus = eventEnum;
		if (!dispatch)
		{
			return;
		}
		for (int i = 0; i < NetDefine.EGameNetStatusList.Count; i++)
		{
			EGameNetEvent eGameNetEvent = NetDefine.EGameNetStatusList.get_Item(i);
			if ((int)((uint)eGameNetEvent & (uint)eventEnum) > 0)
			{
				m_GameNetStatusAdapter.DispatchEvent(eGameNetEvent);
				break;
			}
		}
		m_GameConnectEventAdapter.Dispatch(eventEnum);
	}

	private void OnSocketMsgFinish(INetMsg msg, byte[] bytes, int offset, int size)
	{
		_ = msg is NetMsgData;
	}

	public async void GM_NetReconnect(bool fullReconnect, int millisecondsDelay = 0, bool showMask = true)
	{
		try
		{
			if (GameConnectStatus == EGameConnectStatus.Reconnecting)
			{
				return;
			}
			if (fullReconnect)
			{
				NtfSeq = 0u;
			}
			if (millisecondsDelay > 0)
			{
				BaseSocket expectedSocket = Socket;
				if (expectedSocket == null)
				{
					return;
				}
				SetGameConnectStatus(EGameConnectStatus.Reconnecting);
				expectedSocket.sendFailureHandler = (Action)Delegate.Remove(expectedSocket.sendFailureHandler, new Action(OnConnectBreak));
				expectedSocket.receiveFailureHandler = (Action)Delegate.Remove(expectedSocket.receiveFailureHandler, new Action(OnConnectBreak));
				Disconnect();
				NetManager.ShowNetMask("test reconnecting");
				await UniTask.Delay(millisecondsDelay, ignoreTimeScale: true);
				NetManager.HideNetMask("test reconnecting");
				if (Socket == expectedSocket)
				{
					expectedSocket.sendFailureHandler = (Action)Delegate.Combine(expectedSocket.sendFailureHandler, new Action(OnConnectBreak));
					expectedSocket.receiveFailureHandler = (Action)Delegate.Combine(expectedSocket.receiveFailureHandler, new Action(OnConnectBreak));
					if (GameConnectStatus == EGameConnectStatus.Reconnecting)
					{
						OnConnectBreak();
					}
				}
			}
			else
			{
				Disconnect(isBreak: true);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void GM_StartReplayServer(int port)
	{
	}
}
