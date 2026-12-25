using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomInitInfo
{
	[CompilerGenerated]
	private string _0024GNA;

	[CompilerGenerated]
	private PVPLobbyRoomType _0024hNA;

	[CompilerGenerated]
	private string _0024HNA;

	[CompilerGenerated]
	private int _0024iNA;

	[CompilerGenerated]
	private int _0024INA;

	public Dictionary<GameInitParamType, int> GameInitParams = new Dictionary<GameInitParamType, int>();

	public List<int> IgnoreCharIds = new List<int>();

	public string RoomName
	{
		[CompilerGenerated]
		get
		{
			return _0024GNA;
		}
		[CompilerGenerated]
		set
		{
			_0024GNA = value;
		}
	}

	public PVPLobbyRoomType RoomType
	{
		[CompilerGenerated]
		get
		{
			return _0024hNA;
		}
		[CompilerGenerated]
		set
		{
			_0024hNA = value;
		}
	}

	public string RoomPwd
	{
		[CompilerGenerated]
		get
		{
			return _0024HNA;
		}
		[CompilerGenerated]
		set
		{
			_0024HNA = value;
		}
	}

	public int DanAtLeast
	{
		[CompilerGenerated]
		get
		{
			return _0024iNA;
		}
		[CompilerGenerated]
		set
		{
			_0024iNA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024INA;
		}
		[CompilerGenerated]
		set
		{
			_0024INA = value;
		}
	}

	public PVPLobbyBattleModeType _0024oKb()
	{
		if (!GameInitParams.TryGetValue(GameInitParamType.PVPLobby_BattleMode, out var value))
		{
			return PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal;
		}
		return (PVPLobbyBattleModeType)value;
	}

	public PVPLobbyRoomInitInfo _0024OKb()
	{
		return new PVPLobbyRoomInitInfo
		{
			RoomName = RoomName,
			RoomType = RoomType,
			RoomPwd = RoomPwd,
			DanAtLeast = DanAtLeast,
			BattleSceneId = BattleSceneId,
			GameInitParams = new Dictionary<GameInitParamType, int>(GameInitParams),
			IgnoreCharIds = new List<int>()
		};
	}
}
