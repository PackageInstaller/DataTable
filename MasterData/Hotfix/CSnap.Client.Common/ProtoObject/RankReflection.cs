using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class RankReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RankReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3QvcmFuay5wcm90bxIMcHJvdG9fb2JqZWN0GhJvYmplY3QvdHJv" + "b3AucHJvdG8aEW9iamVjdC91c2VyLnByb3RvIpEBCghSYW5rRGF0YRIQCghy" + "YW5rVHlwZRgBIAEoBRIOCgZkYXRhSWQYAiABKAMSDQoFc2NvcmUYAyABKAMS" + "MAoKZGF0YUVudGl0eRgEIAEoCzIcLnByb3RvX29iamVjdC5SYW5rRGF0YUVu" + "dGl0eRIRCglyYW5rSW5kZXgYBSABKAUSDwoHaXNSb2JvdBgLIAEoCCKcAQoO" + "UmFua0RhdGFFbnRpdHkSLAoIdXNlckRhdGEYBCABKAsyGi5wcm90b19vYmpl" + "Y3QuUmFua1VzZXJEYXRhEi4KCWd1aWxkRGF0YRgFIAEoCzIbLnByb3RvX29i" + "amVjdC5SYW5rR3VpbGREYXRhEiwKCHJvbGVEYXRhGAYgASgLMhoucHJvdG9f" + "b2JqZWN0LlJhbmtSb2xlRGF0YSKJAQoMUmFua1VzZXJEYXRhEg4KBnVzZXJJ" + "ZBgBIAEoDRIyCghiYXNlSW5mbxgCIAEoCzIgLnByb3RvX29iamVjdC5Vc2Vy" + "QmFzZVNpbXBsZVNob3cSNQoIcm9sZUluZm8YAyABKAsyIy5wcm90b19vYmpl" + "Y3QuVXNlclRyb29wUm9sZVNob3dJbmZvIg8KDVJhbmtHdWlsZERhdGEiDgoM" + "UmFua1JvbGVEYXRhKq4CCghSYW5rVHlwZRIICgROb25lEAASCQoFVG93ZXIQ" + "ARILCgdUb3dlcl8xEAISCwoHVG93ZXJfMhADEgsKB1Rvd2VyXzMQBBISCg5B" + "Y3Rpdml0eV9Ub3dlchALEhUKEUluZmluaXRlX1BvaV9NYWluEAwSEgoOSW5m" + "aW5pdGVfUG9pXzEQDRISCg5JbmZpbml0ZV9Qb2lfMhAOEhIKDkluZmluaXRl" + "X1BvaV8zEA8SFQoRQmF0dGxlX1RpcmVfTWVsZWUQEBIYChRBY3Rpdml0eV9N" + "YXRjaFBWUFdpbhAREhsKF0JBVFRMRV9URUFNX1FVSUNLX01BVENIEBMSEwoP" + "QkFUVExFX1NVUlZJVkFMEBQSHAoYQUNUSVZJVFlfQkFUVExFX1NVUlZJVkFM" + "EBVCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0YgZwcm90bzM="), new FileDescriptor[2]
		{
			TroopReflection.Descriptor,
			UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(new Type[1] { typeof(RankType) }, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(RankData), RankData.Parser, new string[6] { "RankType", "DataId", "Score", "DataEntity", "RankIndex", "IsRobot" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankDataEntity), RankDataEntity.Parser, new string[3] { "UserData", "GuildData", "RoleData" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankUserData), RankUserData.Parser, new string[3] { "UserId", "BaseInfo", "RoleInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankGuildData), RankGuildData.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(RankRoleData), RankRoleData.Parser, null, null, null, null)
		}));
	}
}
