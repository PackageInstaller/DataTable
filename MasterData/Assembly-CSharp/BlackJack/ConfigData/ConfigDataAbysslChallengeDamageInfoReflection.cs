using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeDamageInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeDamageInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlRGFtYWdlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8itwEKI0NvbmZpZ0RhdGFBYnlzc2xDaGFs\r\n            bGVuZ2VEYW1hZ2VJbmZvEgoKAklEGAIgASgFEhUKDURhbWFnZUdyb3VwSWQY\r\n            AyABKAUSEgoKU3RhZ2VJbmRleBgEIAEoBRITCgtTdGFnZURhbWFnZRgFIAEo\r\n            BRIcChRGaXJzdENvbXBsZXRlZERyb3BJZBgGIAEoBRIOCgZEcm9wSWQYByAB\r\n            KAUSFgoORGFtYWdlRXZhbHVhdGUYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeDamageInfo), ConfigDataAbysslChallengeDamageInfo.Parser, new string[7] { "ID", "DamageGroupId", "StageIndex", "StageDamage", "FirstCompletedDropId", "DropId", "DamageEvaluate" }, null, null, null)
		}));
	}
}
