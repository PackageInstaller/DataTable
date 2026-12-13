using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenTriggerCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenTriggerCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhU291U2hlblRyaWdnZXJDb25kSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iqwEKIENvbmZpZ0RhdGFTb3VTaGVuVHJpZ2dl\n            ckNvbmRJbmZvEgoKAklEGAIgASgFEj8KDFRyaWdnZXJTdGFnZRgDIAEoDjIp\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNvdVNoZW5UcmlnZ2VyU3RhZ2USCgoC\n            UDEYBCABKAUSCgoCUDIYBSABKAUSCgoCUDMYBiABKAUSCgoCUDQYByABKAUS\n            CgoCUDUYCCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenTriggerCondInfo), ConfigDataSouShenTriggerCondInfo.Parser, new string[7] { "ID", "TriggerStage", "P1", "P2", "P3", "P4", "P5" }, null, null, null)
		}));
	}
}
