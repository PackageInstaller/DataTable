using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleGridTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleGridTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQmF0dGxlR3JpZFR5cGVJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byLhAQocQ29uZmlnRGF0YUJhdHRsZUdyaWRUeXBlSW5m\n            bxIKCgJJRBgCIAEoBRIwCghHcmlkVHlwZRgDIAEoDjIeLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkdyaWRUeXBlEgwKBE5hbWUYBCABKAkSDwoHRmx5Q29zdBgF\n            IAEoBRIQCghXYWxrQ29zdBgGIAEoBRIUCgxRaW5nS3VuZ0Nvc3QYByABKAUS\n            EAoISnVtcENvc3QYCCABKAUSEwoLRmx5SnVtcENvc3QYCSABKAUSFQoNR3Jp\n            ZFN0YXlGbGFncxgKIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleGridTypeInfo), ConfigDataBattleGridTypeInfo.Parser, new string[9] { "ID", "GridType", "Name", "FlyCost", "WalkCost", "QingKungCost", "JumpCost", "FlyJumpCost", "GridStayFlags" }, null, null, null)
		}));
	}
}
