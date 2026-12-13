using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cj5Db25maWdEYXRhVGlhbkRpSm91cm5leU1pbGVzdG9uZVRlYXJsZXNzSGln\r\n            aGVzdExldmVsSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNv\r\n            bmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXAo4\r\n            Q29uZmlnRGF0YVRpYW5EaUpvdXJuZXlNaWxlc3RvbmVUZWFybGVzc0hpZ2hl\r\n            c3RMZXZlbEluZm8SCgoCSUQYAiABKAUSFAoMQmVsb25nR2FtZUlkGAMgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo), ConfigDataTianDiJourneyMilestoneTearlessHighestLevelInfo.Parser, new string[2] { "ID", "BelongGameId" }, null, null, null)
		}));
	}
}
