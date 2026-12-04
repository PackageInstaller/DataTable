using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDsaBattle;

public static class DsDsaBattleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DsDsaBattleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch5kc2FfYmF0dGxlL2RzX2RzYV9iYXR0bGUucHJvdG8SEHByb3RvX2RzYV9i" + "YXR0bGUaF29iamVjdC9kc2FfYmF0dGxlLnByb3RvGhNvYmplY3QvYmF0dGxl" + "LnByb3RvIkcKFGJhdHRsZV9zdGJfam9pbl9yb29tEi8KB3BsYXllcnMYASAD" + "KAsyHi5wcm90b19vYmplY3QucGxheWVyX2pvaW5fcm9vbSJMChpiYXR0bGVf" + "YnRzX3NldHRsZW1lbnRfZGF0YRIuCgpzZXR0bGVtZW50GAogASgLMhoucHJv" + "dG9fb2JqZWN0LkRzU2V0dGxlbWVudCJRCiFiYXR0bGVfYnRzX3RoaW5raW5n" + "X2RhdGFfYW5hbHlzaXMSLAoIaW5mb0xpc3QYASADKAsyGi5wcm90b19vYmpl" + "Y3QuVGhpbmtpbmdEYXRhImoKJmJhdHRsZV9idHNfcGxheWVyX3Rlcm1pbmF0" + "ZV9zZXR0bGVtZW50Ei4KCnNldHRsZW1lbnQYASABKAsyGi5wcm90b19vYmpl" + "Y3QuRHNTZXR0bGVtZW50EhAKCHBsYXllcklkGAIgASgNIiEKH2JhdHRsZV9i" + "dHNfcm9vbV9lbnRyeV9mb3JiaWRkZW4iKQoVYmF0dGxlX3N0Yl9sZWF2ZV9y" + "b29tEhAKCHBsYXllcklkGAEgASgNQhtaGXB4L3Byb3RvL3Byb3RvX2RzYV9i" + "YXR0bGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			DsaBattleReflection.Descriptor,
			BattleReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(battle_stb_join_room), battle_stb_join_room.Parser, new string[1] { "Players" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(battle_bts_settlement_data), battle_bts_settlement_data.Parser, new string[1] { "Settlement" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(battle_bts_thinking_data_analysis), battle_bts_thinking_data_analysis.Parser, new string[1] { "InfoList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(battle_bts_player_terminate_settlement), battle_bts_player_terminate_settlement.Parser, new string[2] { "Settlement", "PlayerId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(battle_bts_room_entry_forbidden), battle_bts_room_entry_forbidden.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(battle_stb_leave_room), battle_stb_leave_room.Parser, new string[1] { "PlayerId" }, null, null, null)
		}));
	}
}
