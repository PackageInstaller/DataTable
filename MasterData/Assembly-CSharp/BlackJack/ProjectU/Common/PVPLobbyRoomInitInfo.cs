using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyRoomInitInfo
{
	[CompilerGenerated]
	private string _0024dMA;

	[CompilerGenerated]
	private PVPLobbyRoomType _0024DMA;

	[CompilerGenerated]
	private string _0024eMA;

	[CompilerGenerated]
	private int _0024EMA;

	[CompilerGenerated]
	private int _0024fMA;

	public Dictionary<GameInitParamType, int> GameInitParams = new Dictionary<GameInitParamType, int>();

	public List<int> IgnoreCharIds = new List<int>();

	public string RoomName
	{
		[CompilerGenerated]
		get
		{
			return _0024dMA;
		}
		[CompilerGenerated]
		set
		{
			_0024dMA = value;
		}
	}

	public PVPLobbyRoomType RoomType
	{
		[CompilerGenerated]
		get
		{
			return _0024DMA;
		}
		[CompilerGenerated]
		set
		{
			_0024DMA = value;
		}
	}

	public string RoomPwd
	{
		[CompilerGenerated]
		get
		{
			return _0024eMA;
		}
		[CompilerGenerated]
		set
		{
			_0024eMA = value;
		}
	}

	public int DanAtLeast
	{
		[CompilerGenerated]
		get
		{
			return _0024EMA;
		}
		[CompilerGenerated]
		set
		{
			_0024EMA = value;
		}
	}

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024fMA;
		}
		[CompilerGenerated]
		set
		{
			_0024fMA = value;
		}
	}

	public PVPLobbyBattleModeType _0024Ekb()
	{
		if (!GameInitParams.TryGetValue(GameInitParamType.PVPLobby_BattleMode, out var value))
		{
			return PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal;
		}
		return (PVPLobbyBattleModeType)value;
	}

	public PVPLobbyRoomInitInfo _0024fkb()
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
