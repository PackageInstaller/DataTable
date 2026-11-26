using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Managers;

public static class AntiCheatManager
{
	private static IAntiCheatAgent _antiCheatAgent;

	private static bool s_reportedAntiCheatEventCreateFailure;

	public static bool IsAceData124Supported()
	{
		return false;
	}

	public static void NotifyPrivacyAgreed()
	{
	}

	public static void Initialize()
	{
		if (_antiCheatAgent == null)
		{
			EnsureAntiCheatEventReady("AntiCheatManager.Initialize");
			_antiCheatAgent = AceRuntimeFactory.Create();
			_antiCheatAgent.Init();
		}
	}

	public static void Dispose()
	{
		_antiCheatAgent?.Dispose();
		_antiCheatAgent = null;
	}

	public static void MarkAppQuitting()
	{
		PCAntiCheatAgent.MarkAppQuitting();
	}

	public static void Logout()
	{
		_antiCheatAgent?.Logout();
	}

	public static bool CanNotifyAceOffline()
	{
		if (!Singleton<NetManager>.isInstanced)
		{
			return false;
		}
		return NetManager.GetChannel(NetChannel.Main)?.Connected ?? false;
	}

	public static void TryNotifyServerOfflineAfterAceLogout()
	{
		if (CanNotifyAceOffline())
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoOffline, null, null, isMask: false);
		}
	}

	public static void TriggerKeyData2(string reason = null)
	{
		IsAceData124Supported();
	}

	public static bool TryCreateProtocolAceData4(out AceAntiData4 aceData4, string reason = null)
	{
		aceData4 = null;
		IsAceData124Supported();
		return false;
	}

	public static bool TryCreateProtocolAceData4Independent(out AceAntiData4 aceData4, string reason = null)
	{
		aceData4 = null;
		IsAceData124Supported();
		return false;
	}

	public static bool EnsureAntiCheatEventReady(string stage)
	{
		if (EventAdapter<EAntiCheatEvent>.instance != null)
		{
			return true;
		}
		try
		{
			EventAdapter<EAntiCheatEvent>.CreateInstance();
		}
		catch (Exception)
		{
			s_reportedAntiCheatEventCreateFailure = true;
			return false;
		}
		if (EventAdapter<EAntiCheatEvent>.instance == null)
		{
			if (!s_reportedAntiCheatEventCreateFailure)
			{
				s_reportedAntiCheatEventCreateFailure = true;
			}
			return false;
		}
		return true;
	}
}
