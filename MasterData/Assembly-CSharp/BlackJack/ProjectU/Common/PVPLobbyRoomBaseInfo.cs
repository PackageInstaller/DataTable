using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomBaseInfo
{
	[CompilerGenerated]
	private int _0024jNA;

	[CompilerGenerated]
	private ulong _0024JNA;

	[CompilerGenerated]
	private ulong _0024kNA;

	[CompilerGenerated]
	private PVPLobbyRoomInitInfo _0024KNA;

	[CompilerGenerated]
	private PVPLobbyRoomState _0024lNA;

	public Dictionary<string, PVPLobbyRoomPlayerBaseInfo> PlayerInfos = new Dictionary<string, PVPLobbyRoomPlayerBaseInfo>();

	[CompilerGenerated]
	private string _0024LNA;

	public Dictionary<string, bool> PlayerState = new Dictionary<string, bool>();

	public List<string> DisconnectUserIds = new List<string>();

	[CompilerGenerated]
	private DateTime _0024mNA;

	public int RoomId
	{
		[CompilerGenerated]
		get
		{
			return _0024jNA;
		}
		[CompilerGenerated]
		set
		{
			_0024jNA = value;
		}
	}

	public ulong RoomSession
	{
		[CompilerGenerated]
		get
		{
			return _0024JNA;
		}
		[CompilerGenerated]
		set
		{
			_0024JNA = value;
		}
	}

	public ulong GameSessionId
	{
		[CompilerGenerated]
		get
		{
			return _0024kNA;
		}
		[CompilerGenerated]
		set
		{
			_0024kNA = value;
		}
	}

	public PVPLobbyRoomInitInfo InitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KNA;
		}
		[CompilerGenerated]
		set
		{
			_0024KNA = value;
		}
	}

	public PVPLobbyRoomState RoomState
	{
		[CompilerGenerated]
		get
		{
			return _0024lNA;
		}
		[CompilerGenerated]
		set
		{
			_0024lNA = value;
		}
	}

	public string HostUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024LNA;
		}
		[CompilerGenerated]
		set
		{
			_0024LNA = value;
		}
	}

	public DateTime CreateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024mNA;
		}
		[CompilerGenerated]
		set
		{
			_0024mNA = value;
		}
	}

	public PVPLobbyRoomBaseInfo()
	{
		RoomId = 0;
		GameSessionId = 0uL;
		RoomState = PVPLobbyRoomState.Opening;
		HostUserId = "";
	}

	public Dictionary<string, object> _0024pKb(string p1)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("rank", (object)InitInfo.DanAtLeast);
		switch (InitInfo._0024oKb())
		{
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus:
			dictionary.set_Item("mode", (object)2);
			dictionary.set_Item("bp", (object)1);
			break;
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic:
			dictionary.set_Item("mode", (object)1);
			dictionary.set_Item("bp", (object)1);
			break;
		default:
			dictionary.set_Item("mode", (object)1);
			dictionary.set_Item("bp", (object)0);
			break;
		}
		int value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_FormationCharNum, out value);
		dictionary.set_Item("heroes", (object)value);
		value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_RoundTime, out value);
		dictionary.set_Item("roundtime", (object)value);
		value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_BackupTime, out value);
		dictionary.set_Item("preparetime", (object)value);
		value = 0;
		InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_RoundNumMax, out value);
		dictionary.set_Item("rounds", (object)value);
		dictionary.set_Item("chanllenger", (object)((HostUserId == p1) ? 1 : 0));
		dictionary.set_Item("ignorecharids", (object)InitInfo.IgnoreCharIds.ToList());
		return dictionary;
	}

	public void _0024PKb(PVPLobbyRoomPlayerBaseInfo p1, bool p2)
	{
		if (p1 != null)
		{
			PlayerInfos.set_Item(p1._0024vKb(), p1);
			PlayerState.set_Item(p1._0024vKb(), false);
			if (p2)
			{
				HostUserId = p1._0024vKb();
			}
		}
	}

	public void _0024qKb(string p1)
	{
		if (!PlayerInfos.ContainsKey(p1))
		{
			return;
		}
		PlayerInfos.Remove(p1);
		PlayerState.Remove(p1);
		if (!(HostUserId == p1))
		{
			return;
		}
		HostUserId = null;
		using (Dictionary<string, PVPLobbyRoomPlayerBaseInfo>.KeyCollection.Enumerator enumerator = PlayerInfos.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				HostUserId = current;
			}
		}
		if (!string.IsNullOrEmpty(HostUserId))
		{
			PlayerState.set_Item(HostUserId, false);
		}
	}

	public bool _0024QKb(int p1)
	{
		if (InitInfo.IgnoreCharIds == null)
		{
			return false;
		}
		return InitInfo.IgnoreCharIds.Contains(p1);
	}

	public List<int> _0024rKb()
	{
		if (InitInfo.IgnoreCharIds == null)
		{
			return new List<int>();
		}
		return InitInfo.IgnoreCharIds.ToList();
	}

	public bool _0024RKb()
	{
		if (RoomState != PVPLobbyRoomState.Opening && RoomState != PVPLobbyRoomState.Matched)
		{
			return RoomState == PVPLobbyRoomState.CanBattle;
		}
		return true;
	}

	public bool _0024sKb()
	{
		return RoomState == PVPLobbyRoomState.CanBattle;
	}

	public bool _0024SKb()
	{
		return RoomState == PVPLobbyRoomState.Battle;
	}

	public bool _0024tKb()
	{
		return PlayerState.Count == ConfigDataPVPLobbySetupInfo.Default.RoomUserNum;
	}

	public bool _0024TKb(string p1)
	{
		if (!PlayerState.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value;
	}

	public bool _0024uKb(string p1)
	{
		foreach (KeyValuePair<string, bool> item in PlayerState)
		{
			if ((string.IsNullOrEmpty(p1) || !(item.Key == p1)) && !item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public PVPLobbyBattleModeType _0024UKb()
	{
		return InitInfo._0024oKb();
	}
}
