using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class BattleSurvivalReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSurvivalReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhkYi9iYXR0bGVfc3Vydml2YWwucHJvdG8SCHByb3RvX2RiIjwKFVVzZXJT" + "dXJ2aXZhbExldmVsSW5mbxINCgVsZXZlbBgBIAEoBRIUCgxiZXN0UGFzc1Rp" + "bWUYAiABKAUiUAoQVXNlclN1cnZpdmFsSW5mbxI8ChNsZXZlbF9zdXJ2aXZh" + "bF9pbmZvGAEgAygLMh8ucHJvdG9fZGIuVXNlclN1cnZpdmFsTGV2ZWxJbmZv" + "QhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserSurvivalLevelInfo), UserSurvivalLevelInfo.Parser, new string[2] { "Level", "BestPassTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserSurvivalInfo), UserSurvivalInfo.Parser, new string[1] { "LevelSurvivalInfo" }, null, null, null)
		}));
	}
}
