using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class AccountReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AccountReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChBkYi9hY2NvdW50LnByb3RvEghwcm90b19kYiKuAQoJQ2hhcmFjdGVyEhAK" + "CHNlcnZlcklkGAEgASgFEgwKBGd1aWQYAiABKAQSDAoEbmFtZRgDIAEoCRIQ" + "CghjcmVhdGVUcxgEIAEoAxIRCglsYXN0TG9naW4YBSABKAgSDQoFbGV2ZWwY" + "BiABKAUSEQoJZ3VpbGROYW1lGAcgASgJEg0KBXBvd2VyGAggASgDEg4KBmF2" + "YXRhchgJIAEoBRINCgVpc05ldxgKIAEoCCIyCgdBY2NvdW50EicKCmNoYXJh" + "Y3RlcnMYASADKAsyEy5wcm90b19kYi5DaGFyYWN0ZXIilAEKD0FjY291bnRM" + "b2dpbk1nchImCgl3aGl0ZUxpc3QYASABKAsyEy5wcm90b19kYi5XaGl0ZUxp" + "c3QSJgoJYmxhY2tMaXN0GAIgASgLMhMucHJvdG9fZGIuQmxhY2tMaXN0EjEK" + "C3NwZWNpYWxMaXN0GAMgASgLMhwucHJvdG9fZGIuU3BlY2lhbEFjY291bnRM" + "aXN0IjUKB0lwUmFuZ2USCgoCaWQYASABKAQSDwoHaXBTdGFydBgCIAEoCRIN" + "CgVpcEVuZBgDIAEoCSKWAQoJV2hpdGVMaXN0EjMKCGlwUmFuZ2VzGAEgAygL" + "MiEucHJvdG9fZGIuV2hpdGVMaXN0LklwUmFuZ2VzRW50cnkSEAoIYWNjb3Vu" + "dHMYAiADKAkaQgoNSXBSYW5nZXNFbnRyeRILCgNrZXkYASABKAQSIAoFdmFs" + "dWUYAiABKAsyES5wcm90b19kYi5JcFJhbmdlOgI4ASIdCglCbGFja0xpc3QS" + "EAoIYWNjb3VudHMYAiADKAkiJQoRUmViYXRlQWNjb3VudExpc3QSEAoIYWNj" + "b3VudHMYASADKAkiJQoSU3BlY2lhbEFjY291bnRMaXN0Eg8KB2FjY291bnQY" + "ASADKAlCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(Character), Character.Parser, new string[10] { "ServerId", "Guid", "Name", "CreateTs", "LastLogin", "Level", "GuildName", "Power", "Avatar", "IsNew" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Account), Account.Parser, new string[1] { "Characters" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AccountLoginMgr), AccountLoginMgr.Parser, new string[3] { "WhiteList", "BlackList", "SpecialList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(IpRange), IpRange.Parser, new string[3] { "Id", "IpStart", "IpEnd" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(WhiteList), WhiteList.Parser, new string[2] { "IpRanges", "Accounts" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(BlackList), BlackList.Parser, new string[1] { "Accounts" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RebateAccountList), RebateAccountList.Parser, new string[1] { "Accounts" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SpecialAccountList), SpecialAccountList.Parser, new string[1] { "Account" }, null, null, null)
		}));
	}
}
