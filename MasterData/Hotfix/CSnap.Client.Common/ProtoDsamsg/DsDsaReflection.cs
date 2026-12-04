using System;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public static class DsDsaReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DsDsaReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChBkc2EvZHNfZHNhLnByb3RvEgxwcm90b19kc2Ftc2ciCwoJYnRzX2xvZ2lu" + "Ig0KC2J0c19xdWl0X2RzIgsKCWJ0c19oZWFydCIYChZidHNfZm9yYmlkX2Ny" + "ZWF0ZV9yb29tIiIKDmJ0c19sZWF2ZV9yb29tEhAKCHBsYXllcklkGAEgASgN" + "IhIKEGJ0c19kZXN0cm95X3Jvb20iLwoPYnRzX2NyZWF0ZV9yb29tEhAKCGJh" + "dHRsZUlkGAEgASgFEgoKAm9rGAIgASgIIkgKD3N0Yl9jcmVhdGVfcm9vbRIN" + "CgVtYXBJZBgBIAEoBRIQCghiYXR0bGVJZBgCIAEoBRIUCgxleHRlbmRNb2Rl" + "SWQYAyABKAUiQAoNc3RiX2pvaW5fcm9vbRIvCgdwbGF5ZXJzGAEgAygLMh4u" + "cHJvdG9fZHNhbXNnLnBsYXllcl9qb2luX3Jvb20iIwoPc3RiX2tpY2tfcGxh" + "eWVyEhAKCHBsYXllcklkGAEgASgNIiYKDWJ0c19qb2luX3Jvb20SFQoNZmFp" + "bGVkUGxheWVycxgBIAMoDSJ5ChBwbGF5ZXJfam9pbl9yb29tEhAKCHBsYXll" + "cklkGAEgASgNEhIKCnBsYXllck5hbWUYAiABKAkSDgoGdGVhbUlkGAMgASgN" + "EhEKCXRlYW1JbmRleBgEIAEoDRIOCgZyb2xlSWQYBSABKA0SDAoEaXNBaRgG" + "IAEoCCK8AgoVc3RiX2NyZWF0ZV9yb29tX2V4dHJhEg0KBW1hcElkGAEgASgF" + "EhAKCGJhdHRsZUlkGAIgASgFEhQKDGV4dGVuZE1vZGVJZBgDIAEoBRISCgpt" + "YXBHcm91cElkGAQgASgFEhEKCW1vZGVQYXJhbRgFIAEoBRIXCg9pbml0TWVt" + "YmVyQ291bnQYBiABKAUSFwoPaXNfYWlfdGVzdF9tb2RlGAcgASgIEhAKCGdh" + "bWVfd2F5GAggASgFEkwKDWxvYmJ5X2NvbnRyb2wYCSADKAsyNS5wcm90b19k" + "c2Ftc2cuc3RiX2NyZWF0ZV9yb29tX2V4dHJhLkxvYmJ5Q29udHJvbEVudHJ5" + "GjMKEUxvYmJ5Q29udHJvbEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgC" + "IAEoBToCOAFCF1oVcHgvcHJvdG8vcHJvdG9fZHNhbXNnYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(bts_login), bts_login.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_quit_ds), bts_quit_ds.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_heart), bts_heart.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_forbid_create_room), bts_forbid_create_room.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_leave_room), bts_leave_room.Parser, new string[1] { "PlayerId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_destroy_room), bts_destroy_room.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_create_room), bts_create_room.Parser, new string[2] { "BattleId", "Ok" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(stb_create_room), stb_create_room.Parser, new string[3] { "MapId", "BattleId", "ExtendModeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(stb_join_room), stb_join_room.Parser, new string[1] { "Players" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(stb_kick_player), stb_kick_player.Parser, new string[1] { "PlayerId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(bts_join_room), bts_join_room.Parser, new string[1] { "FailedPlayers" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(player_join_room), player_join_room.Parser, new string[6] { "PlayerId", "PlayerName", "TeamId", "TeamIndex", "RoleId", "IsAi" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(stb_create_room_extra), stb_create_room_extra.Parser, new string[9] { "MapId", "BattleId", "ExtendModeId", "MapGroupId", "ModeParam", "InitMemberCount", "IsAiTestMode", "GameWay", "LobbyControl" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
