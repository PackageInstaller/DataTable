using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Login;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using ProtoBuf;
using Protocal.ErrCode;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Core.Net;

public sealed class NetManager : Singleton<NetManager>
{
	public class NetOptions : Options
	{
		public float TcpSocketTimeout;

		public bool EnableKcp;

		public bool EnableSsl;

		public bool SkipSslCertificateValidation;
	}

	private static readonly Dictionary<System.Delegate, OnNetMsgCallback> s_GenericListeners = new Dictionary<System.Delegate, OnNetMsgCallback>();

	private static bool s_isOpenLog;

	private static readonly int[] s_defaultNetLogBlackList = new int[1] { 504 };

	private static int[] s_netLogBlackList = s_defaultNetLogBlackList;

	private static int[] s_netLogWhiteList = Array.Empty<int>();

	private static bool s_ConfiguredEnableKcp = false;

	private static KcpSocketOptions s_KcpSocketOptionsForNewConnection = KcpSocketOptions.Default.Sanitize();

	public const string KEY_NetLogOpen_ENABLE = "KEY_NetLogOpen_ENABLE";

	public static bool EnableHeartReconnect = false;

	private readonly Dictionary<NetChannel, IChannel> m_Channels = new Dictionary<NetChannel, IChannel>();

	private MainChannel m_MainChannel;

	private static readonly float s_MaskTime = 10f;

	private int m_NetMaskNum;

	public static bool IsOpenLog
	{
		get
		{
			return s_isOpenLog;
		}
		set
		{
			s_isOpenLog = value;
		}
	}

	public static float TcpSocketTimeout { get; private set; }

	public static bool EnableKcp { get; private set; } = false;

	public static bool EnableSsl { get; private set; } = false;

	public static bool SkipSslCertificateValidation { get; private set; } = false;

	public static bool IsReconnecting => GameConnectStatus == EGameConnectStatus.Reconnecting;

	public static uint PlayerID => AzurWorld.playerMgr.myPlayerId;

	public static EGameConnectStatus GameConnectStatus => Singleton<NetManager>.p_instance?.m_MainChannel?.GameConnectStatus ?? EGameConnectStatus.None;

	public static void ResetTransportForNewLogin()
	{
		EnableKcp = s_ConfiguredEnableKcp;
	}

	public static bool TryFallbackToTcpForCurrentLogin()
	{
		if (!EnableKcp)
		{
			return false;
		}
		EnableKcp = false;
		return true;
	}

	public static KcpSocketOptions CreateKcpSocketOptions()
	{
		return s_KcpSocketOptionsForNewConnection.Clone();
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		if (options is NetOptions netOptions)
		{
			TcpSocketTimeout = netOptions.TcpSocketTimeout;
			s_ConfiguredEnableKcp = netOptions.EnableKcp;
			EnableKcp = s_ConfiguredEnableKcp;
			EnableSsl = netOptions.EnableSsl;
			SkipSslCertificateValidation = netOptions.SkipSslCertificateValidation;
		}
		s_isOpenLog = false;
		InitializeMainChannel();
		UpdateSource.AddIndependentUpdate(Update, "NetManager");
		if (EnableKcp)
		{
			_ = EnableSsl;
		}
		else
		{
			_ = EnableSsl;
		}
	}

	public static void AddListener<T>(CSProtoIDType protoId, Action<int, T> call, NetChannel channel = NetChannel.Main) where T : IExtensible
	{
		OnNetMsgCallback onNetMsgCallback = (int errorCode, object obj) =>
		{
			call(errorCode, (T)obj);
		};
		s_GenericListeners.Add(call, onNetMsgCallback);
		AddListener(protoId, onNetMsgCallback, channel);
	}

	public static void AddListener(CSProtoIDType protoId, OnNetMsgCallback call, NetChannel channel = NetChannel.Main)
	{
		IChannel channel2 = GetChannel(channel);
		if (channel2 != null)
		{
			channel2.AddListener((int)protoId, call);
		}
		else
		{
			UnityEngine.Debug.LogError($"Can't get channel {channel}");
		}
	}

	public static void RemoveListener<T>(CSProtoIDType protoId, Action<int, T> call, NetChannel channel = NetChannel.Main)
	{
		if (s_GenericListeners.Remove(call, out var value))
		{
			RemoveListener(protoId, value);
		}
	}

	public static void RemoveListener(CSProtoIDType protoId, OnNetMsgCallback call, NetChannel channel = NetChannel.Main)
	{
		GetChannel(channel)?.RemoveListener((int)protoId, call);
	}

	public static void SendMessage(CSProtoIDType protoId, IExtensible data = null, OnNetMsgCallback callback = null, bool isMask = true, NetChannel channel = NetChannel.Main)
	{
		NetMsgData netMsgData = NetMsgData.Get();
		netMsgData.SetData((ushort)protoId, PlayerID, data, callback, isMask);
		SendMsg(netMsgData, channel);
	}

	private static void SendMsg(NetMsgData data, NetChannel channel = NetChannel.Main)
	{
		IChannel channel2 = GetChannel(channel);
		if (channel2 != null)
		{
			channel2.Send(data);
		}
		else
		{
			UnityEngine.Debug.LogError($"Can't get channel {channel}");
		}
	}

	public static void Connect(string ip, int port, NetChannel channel = NetChannel.Main, Action sucCallback = null, Action failedCallback = null)
	{
		IChannel channel2 = GetChannel(channel);
		if (channel2 == null)
		{
			UnityEngine.Debug.LogError($"Can't get channel {channel}");
			return;
		}
		if (channel2.Socket != null)
		{
			channel2.DisposeSocket();
		}
		if (EnableKcp && channel2 is MainChannel mainChannel)
		{
			mainChannel.ResetKcpConv();
		}
		channel2.Connect(ip, port, sucCallback, failedCallback);
	}

	public static void DisposeSocket(NetChannel channel = NetChannel.Main)
	{
		IChannel channel2 = GetChannel(channel);
		channel2?.DisposeSocket();
		if (channel2 is MainChannel mainChannel)
		{
			mainChannel.ClearClientCache(clearAll: true);
		}
	}

	public static void DisposeAllSocket()
	{
		foreach (KeyValuePair<NetChannel, IChannel> channel in Singleton<NetManager>.p_instance.m_Channels)
		{
			channel.Value.DisposeSocket();
			if (channel.Value is MainChannel mainChannel)
			{
				mainChannel.ClearClientCache(clearAll: true);
			}
		}
	}

	public static void Disconnect(NetChannel channel = NetChannel.Main)
	{
		GetChannel(channel)?.Disconnect();
	}

	public static bool HasSocket(NetChannel channel = NetChannel.Main)
	{
		IChannel channel2 = GetChannel(channel);
		if (channel2 != null)
		{
			return channel2.Socket != null;
		}
		return false;
	}

	public static T CreateChannel<T>(NetChannel channelType, object param = null) where T : IChannel, new()
	{
		if (Singleton<NetManager>.p_instance.m_Channels.ContainsKey(channelType))
		{
			UnityEngine.Debug.LogError($"{channelType} already exist");
			return default;
		}
		T val = new T();
		Singleton<NetManager>.p_instance.m_Channels.Add(channelType, val);
		val.Initialize(param);
		return val;
	}

	public static void DisposeChannel(NetChannel channelType)
	{
		if (Singleton<NetManager>.p_instance.m_Channels.Remove(channelType, out var value))
		{
			value.Dispose();
		}
	}

	public static IChannel GetChannel(NetChannel channelType)
	{
		Singleton<NetManager>.p_instance.m_Channels.TryGetValue(channelType, out var value);
		return value;
	}

	public static NetPluginBase GetPlugin(NetChannel channelType, ENetPluginType type)
	{
		if (Singleton<NetManager>.p_instance.m_Channels.TryGetValue(channelType, out var value))
		{
			return value.GetPlugin(type);
		}
		return null;
	}

	public override void Update()
	{
		base.Update();
		foreach (KeyValuePair<NetChannel, IChannel> channel in m_Channels)
		{
			channel.Value.OnUpdate();
		}
	}

	public override void Dispose()
	{
		foreach (KeyValuePair<NetChannel, IChannel> channel in m_Channels)
		{
			channel.Value.Dispose();
		}
		m_Channels.Clear();
		ProtoFactory.Clear();
		UpdateSource.RemoveIndependentUpdate(Update);
		base.Dispose();
	}

	[Conditional("MANJUU_ENABLE_LOG")]
	[Obsolete("此方法废弃，请直接使用MJLog")]
	public static void Log(string content)
	{
	}

	[Obsolete("此方法废弃，请直接使用MJLog")]
	public static void Error(string content)
	{
	}

	[Conditional("MANJUU_ENABLE_LOG")]
	[Obsolete("此方法废弃，请直接使用MJLog")]
	public static void Warn(string content)
	{
	}

	[Conditional("MANJUU_ENABLE_LOG")]
	public static void PrintNetLog(string str = "", int msgId = 0, object msgData = null, CSProtoIDType protoName = (CSProtoIDType)0)
	{
	}

	public static bool IsNetLogMsgAllowed(int msgId)
	{
		if (!IsOpenLog)
		{
			return false;
		}
		if (Array.IndexOf(s_netLogBlackList, msgId) >= 0)
		{
			return false;
		}
		int[] array = s_netLogWhiteList;
		if (array.Length != 0)
		{
			return Array.IndexOf(array, msgId) >= 0;
		}
		return true;
	}

	public static void ShowErrorCodeTip(CSProtoIDType protoId, ErrCodeType errCode)
	{
		ShowErrorCodeTip((int)protoId, (int)errCode);
	}

	public static void ShowErrorCodeFlyMsg(int errCode)
	{
		WorldAdapter.ShowFlyMsg(TDErrorCodeTable.GetErrorCodeName(errCode));
	}

	public static void ShowErrorCodeTip(int protoId, int errCode)
	{
		if (errCode != 0 && errCode != ClientProtocal.ClientCallBackErrorCode && (protoId != 6546 || errCode != 10008) && !NetDefine.NetErrCodeIgnoreSet.Contains(errCode))
		{
			Action callback = (IsBackToLoginError((ErrCodeType)errCode) ? new Action(BackToLogin) : null);
			TDErrorCode data = TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetData(errCode);
			if (((!(data != null) || data.type == 0) ? 1 : data.type) == 2)
			{
				OnShowErrorFlyMsg((ErrCodeType)errCode, callback);
			}
			else
			{
				OnShowErrorTip((ErrCodeType)errCode, callback);
			}
		}
	}

	private static bool IsBackToLoginError(ErrCodeType errorCode)
	{
		if (errorCode >= ErrCodeType.ErrCodeSysBusy && errorCode <= ErrCodeType.ErrCodeServerNotReach)
		{
			return true;
		}
		return errorCode == ErrCodeType.ErrCodeKickByGS;
	}

	private static void OnShowErrorTip(ErrCodeType errCode, Action callback)
	{
		string errorCodeName = TDErrorCodeTable.GetErrorCodeName((int)errCode);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = errorCodeName;
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.hideConfirm = true;
		pageCommonTipParams.closeCallback = callback;
		pageCommonTipParams.cancelCallback = callback;
		GameUtil.ShowNetCommonTip(pageCommonTipParams);
	}

	private static void OnShowErrorFlyMsg(ErrCodeType errCode, Action callback)
	{
		WorldAdapter.ShowFlyMsg(TDErrorCodeTable.GetErrorCodeName((int)errCode));
		callback?.Invoke();
	}

	public static void RegisterGameNetStateEvent(EGameNetEvent eventEnum, IEventDispatcher<EGameNetEvent>.Listener listener)
	{
		Singleton<NetManager>.p_instance.m_MainChannel.RegisterGameNetStateEvent(eventEnum, listener);
	}

	public static void UnregisterGameNetStateEvent(EGameNetEvent eventEnum, IEventDispatcher<EGameNetEvent>.Listener listener)
	{
		Singleton<NetManager>.p_instance.m_MainChannel.UnregisterGameNetStateEvent(eventEnum, listener);
	}

	public static void RegisterGameConnectEvent(EGameConnectStatus eventEnum, IEventDispatcher<EGameConnectStatus>.Listener listener)
	{
		Singleton<NetManager>.p_instance.m_MainChannel.RegisterGameConnectEvent(eventEnum, listener);
	}

	public static void UnregisterGameConnectEvent(EGameConnectStatus eventEnum, IEventDispatcher<EGameConnectStatus>.Listener listener)
	{
		Singleton<NetManager>.p_instance.m_MainChannel.UnregisterGameConnectEvent(eventEnum, listener);
	}

	private void InitializeMainChannel()
	{
		m_MainChannel = CreateChannel<MainChannel>(NetChannel.Main);
	}

	public static void BackToLogin()
	{
		DisposeSocket();
		LoginManager.Back2Login();
	}

	public static void NetCommonTip(PageCommonTipParams param)
	{
		GameUtil.ShowNetCommonTip(param);
	}

	public static uint SendMessageLua(int protoId, byte[] bytes, bool isMask, bool isLogin, NetChannel channel)
	{
		NetMsgData netMsgData = NetMsgData.Get();
		netMsgData.SetData((ushort)protoId, PlayerID, bytes, null, isMask, isLogin);
		SendMsg(netMsgData, channel);
		return netMsgData.seqNo;
	}

	public static void AddLuaProto(ushort msgId)
	{
		ClientProtocal.LuaProtoHash.TryAdd(msgId, 1);
	}

	public static void RemoveLuaProto(ushort msgId)
	{
		ClientProtocal.LuaProtoHash.TryRemove(msgId, out var _);
	}

	public static void ShowNetMask(string log = null)
	{
		Singleton<NetManager>.p_instance.ShowMask(log);
	}

	public static void HideNetMask(string log = null, int num = 1)
	{
		Singleton<NetManager>.p_instance.HideMask(log, num);
	}

	public static void ClearNetMask()
	{
		Singleton<NetManager>.p_instance?.ClearMask();
	}

	private void ShowMask(string log = null)
	{
		m_NetMaskNum++;
		if (m_NetMaskNum == 1)
		{
			UIManager.Open("pageNetworkWaiting");
		}
	}

	private void HideMask(string log = null, int num = 1)
	{
		m_NetMaskNum -= num;
		if (m_NetMaskNum <= 0)
		{
			m_NetMaskNum = 0;
			UIManager.Close("pageNetworkWaiting");
		}
	}

	private void ClearMask()
	{
		m_NetMaskNum = 0;
		UIManager.Close("pageNetworkWaiting");
	}
}
