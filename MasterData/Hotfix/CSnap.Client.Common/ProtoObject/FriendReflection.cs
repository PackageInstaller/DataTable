using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class FriendReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FriendReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNvYmplY3QvZnJpZW5kLnByb3RvEgxwcm90b19vYmplY3QaEW9iamVjdC91" + "c2VyLnByb3RvIpUBCg5GcmllbmRCYXNlSW5mbxI6ChBiYXNlX3NpbXBsZV9z" + "aG93GAEgASgLMiAucHJvdG9fb2JqZWN0LlVzZXJCYXNlU2ltcGxlU2hvdxIN" + "CgVzdGF0ZRgEIAEoBRIWCg5sYXN0T25saW5lVGltZRgFIAEoAxISCgpsaWtl" + "ZENvdW50GAYgASgFEgwKBHRpbWUYByABKAMiXwoRRnJpZW5kSW52aXRlUGFy" + "YW0SFQoNbG9iYnlfbW9kZV9pZBgBIAEoBRISCgptb2RlX3BhcmFtGAIgASgF" + "EhIKCmRzX3ZlcnNpb24YAyABKAUSCwoDZGFuGAQgASgFIkAKCUFwcGx5SW5m" + "bxIOCgZ1c2VySWQYASABKA0SEAoIdXNlck5hbWUYAiABKAkSEQoJYXBwbHlU" + "aW1lGAMgASgDKrcBCglGUklFTkRfT1ASEwoPRlJJRU5EX09QX0FQUExZEAAS" + "GQoVRlJJRU5EX09QX0FQUExZX0FHUkVFEAESFAoQRlJJRU5EX09QX0RFTEVU" + "RRADEhMKD0ZSSUVORF9PUF9CTEFDSxAEEhQKEEZSSUVORF9PUF9JTlZJVEUQ" + "BRIaChZGUklFTkRfT1BfSU5WSVRFX0FHUkVFEAYSHQoZRlJJRU5EX09QX0FE" + "RF9JTU1FRElBVEVMWRAHKmYKEkZSSUVORF9VUERBVEVfVFlQRRIHCgNBREQQ" + "ABIKCgZERUxFVEUQARIJCgVCTEFDSxACEhAKDERFTEVURV9CTEFDSxADEh4K" + "GkRFTEVURV9QRU5ESU5HX0FQUExJQ0FUSU9OEAQqbwoQRlJJRU5EX1ZJRVdf" + "VFlQRRIPCgtWSUVXX0ZSSUVORBAAEg4KClZJRVdfQkxBQ0sQARISCg5WSUVX" + "X1JFQ09NTUVORBACEg4KClZJRVdfQVBQTFkQAxIWChJWSUVXX1JFQ0VOVF9C" + "QVRUTEUQBCo2ChJGUklFTkRfSU5WSVRFX1RZUEUSDwoLSU5WSVRFX1RFQU0Q" + "ABIPCgtJTlZJVEVfUk9PTRABKkIKFkZSSUVORF9BUFBMWV9KT0lOX1RZUEUS" + "EwoPQVBQTFlfSk9JTl9URUFNEAASEwoPQVBQTFlfSk9JTl9ST09NEAEqdgoP" + "VXNlck9ubGluZVN0YXRlEgsKB09GRkxJTkUQABIKCgZPTkxJTkUQARIMCghN" + "QVRDSElORxACEg0KCUluX0JhdHRsZRADEgsKB0lOX1RFQU0QBBILCgdJTl9S" + "T09NEAUSEwoPQkFUVExFX0JBTl9QSUNLEAZCF1oVcHgvcHJvdG8vcHJvdG9f" + "b2JqZWN0YgZwcm90bzM="), new FileDescriptor[1] { UserReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[6]
		{
			typeof(FRIEND_OP),
			typeof(FRIEND_UPDATE_TYPE),
			typeof(FRIEND_VIEW_TYPE),
			typeof(FRIEND_INVITE_TYPE),
			typeof(FRIEND_APPLY_JOIN_TYPE),
			typeof(UserOnlineState)
		}, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(FriendBaseInfo), FriendBaseInfo.Parser, new string[5] { "BaseSimpleShow", "State", "LastOnlineTime", "LikedCount", "Time" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FriendInviteParam), FriendInviteParam.Parser, new string[4] { "LobbyModeId", "ModeParam", "DsVersion", "Dan" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ApplyInfo), ApplyInfo.Parser, new string[3] { "UserId", "UserName", "ApplyTime" }, null, null, null)
		}));
	}
}
