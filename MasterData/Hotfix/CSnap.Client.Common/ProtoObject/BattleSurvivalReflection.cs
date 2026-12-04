using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattleSurvivalReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSurvivalReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxvYmplY3QvYmF0dGxlX3N1cnZpdmFsLnByb3RvEgxwcm90b19vYmplY3Qi" + "PAoVVXNlclN1cnZpdmFsTGV2ZWxJbmZvEg0KBWxldmVsGAEgASgFEhQKDGJl" + "c3RQYXNzVGltZRgCIAEoBSJUChBVc2VyU3Vydml2YWxJbmZvEkAKE2xldmVs" + "X3N1cnZpdmFsX2luZm8YASADKAsyIy5wcm90b19vYmplY3QuVXNlclN1cnZp" + "dmFsTGV2ZWxJbmZvQhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserSurvivalLevelInfo), UserSurvivalLevelInfo.Parser, new string[2] { "Level", "BestPassTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserSurvivalInfo), UserSurvivalInfo.Parser, new string[1] { "LevelSurvivalInfo" }, null, null, null)
		}));
	}
}
