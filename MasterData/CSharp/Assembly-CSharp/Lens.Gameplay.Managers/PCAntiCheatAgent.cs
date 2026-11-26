using System;
using System.Collections;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using MJUnionSDK;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class PCAntiCheatAgent : IAntiCheatAgent
{
	public class AntiCheatWatchDog : MonoBehaviour
	{
		private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(0.09f);

		public PCAntiCheatAgent Parent;

		private void Start()
		{
			StartCoroutine(Check());
		}

		private void OnApplicationQuit()
		{
			s_isAppQuitting = true;
		}

		private IEnumerator Check()
		{
			while (true)
			{
				Parent.Sync();
				yield return _waitForSeconds;
			}
		}
	}

	private readonly IAcePcSdkBridge _sdk;

	private AntiCheatWatchDog _watchDog;

	private bool _isLoggedIn;

	private int _onPacketReceivedCount;

	private static bool s_isAppQuitting;

	private static bool s_hasDeinited;

	internal bool IsLoggedIn => _isLoggedIn;

	internal PCAntiCheatAgent(IAcePcSdkBridge sdk)
	{
		_sdk = sdk ?? throw new ArgumentNullException("sdk");
	}

	public static void MarkAppQuitting()
	{
		s_isAppQuitting = true;
	}

	public void Init()
	{
		if (!_sdk.IsInitialized)
		{
			_ = _sdk.Initialize().Success;
		}
		if (Singleton<NetManager>.isInstanced)
		{
			try
			{
				NetManager.AddListener(CSProtoIDType.CSProtoAceServerTicket, OnLoginSuccess);
			}
			catch (Exception)
			{
			}
			try
			{
				NetManager.AddListener(CSProtoIDType.CSProtoAceDownLoad, OnReceived);
			}
			catch (Exception)
			{
			}
			if (AntiCheatManager.EnsureAntiCheatEventReady("PCAntiCheatAgent.Init"))
			{
				EventAdapter<EAntiCheatEvent>.instance.Listen(EAntiCheatEvent.OnReport, OnReport);
			}
		}
	}

	public void Dispose()
	{
		Logout();
		if (_sdk.IsInitialized && !s_hasDeinited && s_isAppQuitting)
		{
			_sdk.Deinitialize();
			s_hasDeinited = true;
		}
		_isLoggedIn = false;
		if (Singleton<NetManager>.isInstanced)
		{
			NetManager.RemoveListener(CSProtoIDType.CSProtoAceServerTicket, OnLoginSuccess);
			NetManager.RemoveListener(CSProtoIDType.CSProtoAceDownLoad, OnReceived);
		}
		if (EventAdapter<EAntiCheatEvent>.instance != null)
		{
			EventAdapter<EAntiCheatEvent>.instance.Cancel(EAntiCheatEvent.OnReport, OnReport);
		}
	}

	private void OnLoginSuccess(int code, object obj)
	{
		if (_isLoggedIn)
		{
			return;
		}
		if (!(obj is AceData aceData))
		{
			SendAceTicketAck(1u);
			return;
		}
		string openId = MJSDKManager.userInfo.openId;
		if (!_sdk.IsInitialized)
		{
			SendAceTicketAck(1u);
			return;
		}
		AcePcCallResult result = _sdk.Login(openId, aceData.data);
		SendAceTicketAck(ToAceTicketAckCode(result));
		if (!result.Success)
		{
			_isLoggedIn = false;
			return;
		}
		_isLoggedIn = true;
		_watchDog = new GameObject("[Ace WatchDog]").AddComponent<AntiCheatWatchDog>();
		_watchDog.Parent = this;
		UnityEngine.Object.DontDestroyOnLoad(_watchDog.gameObject);
	}

	private void OnReport(EAntiCheatEvent tEvent, VarList args)
	{
		args.GetInt(0);
		args.GetString(1);
		args.GetString(2);
		args.GetString(3);
	}

	private void OnReceived(int code, object obj)
	{
		if (_sdk.IsInitialized && obj is AceData aceData)
		{
			AcePcCallResult acePcCallResult = _sdk.Receive(aceData.data);
			_onPacketReceivedCount++;
			_ = acePcCallResult.Success;
		}
	}

	public void Logout()
	{
		if (_watchDog != null)
		{
			UnityEngine.Object.Destroy(_watchDog.gameObject);
			_watchDog = null;
		}
		if (AntiCheatManager.CanNotifyAceOffline())
		{
			if (_isLoggedIn && _sdk.IsInitialized)
			{
				_sdk.Logout();
				_isLoggedIn = false;
			}
			AntiCheatManager.TryNotifyServerOfflineAfterAceLogout();
		}
	}

	private static uint ToAceTicketAckCode(AcePcCallResult result)
	{
		if (result.Success)
		{
			return 0u;
		}
		if (result.Code == 0)
		{
			return 1u;
		}
		return (uint)result.Code;
	}

	private static void SendAceTicketAck(uint ackCode)
	{
		if (Singleton<NetManager>.isInstanced)
		{
			IChannel channel = NetManager.GetChannel(NetChannel.Main);
			if (channel != null && channel.Connected)
			{
				CSUint32 data = new CSUint32
				{
					u32 = ackCode
				};
				NetManager.SendMessage(CSProtoIDType.CSProtoAceTicketAck, data, null, isMask: false);
			}
		}
	}

	private void Sync()
	{
		if (_sdk.IsInitialized && _sdk.TryGetPacket(out var packet).Success)
		{
			AceData data = new AceData
			{
				data = packet
			};
			NetManager.SendMessage(CSProtoIDType.CSProtoAceUpload, data);
		}
	}
}
