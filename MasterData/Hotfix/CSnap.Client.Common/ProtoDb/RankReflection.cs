using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class RankReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RankReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9yYW5rLnByb3RvEghwcm90b19kYhoSZGIvdXNlcl9iYXNlLnByb3Rv" + "IvEBCghSYW5rRGF0YRIRCgl0aW1lU3RhbXAYASABKAMSDgoGZGF0YUlkGAIg" + "ASgDEg0KBXNjb3JlGAMgASgDEhAKCHJhbmtUeXBlGAQgASgFEhAKCGRhdGFU" + "eXBlGAUgASgFEigKCHVzZXJEYXRhGAYgASgLMhYucHJvdG9fZGIuUmFua1Vz" + "ZXJEYXRhEioKCWd1aWxkRGF0YRgHIAEoCzIXLnByb3RvX2RiLlJhbmtHdWls" + "ZERhdGESKAoIcm9sZURhdGEYCCABKAsyFi5wcm90b19kYi5SYW5rUm9sZURh" + "dGESDwoHaXNSb2JvdBgLIAEoCCJSCgxSYW5rVXNlckRhdGESDgoGdXNlcklk" + "GAEgASgNEhAKCHVzZXJOYW1lGAIgASgJEiAKBGhlYWQYAyABKAsyEi5wcm90" + "b19kYi5Vc2VySGVhZCIPCg1SYW5rR3VpbGREYXRhIg4KDFJhbmtSb2xlRGF0" + "YUITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[1] { UserBaseReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(RankData), RankData.Parser, new string[9] { "TimeStamp", "DataId", "Score", "RankType", "DataType", "UserData", "GuildData", "RoleData", "IsRobot" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankUserData), RankUserData.Parser, new string[3] { "UserId", "UserName", "Head" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankGuildData), RankGuildData.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankRoleData), RankRoleData.Parser, null, null, null, null)
		}));
	}
}
