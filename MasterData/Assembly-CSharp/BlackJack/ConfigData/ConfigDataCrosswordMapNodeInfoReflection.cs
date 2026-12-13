using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrosswordMapNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrosswordMapNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQ3Jvc3N3b3JkTWFwTm9kZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImcKHkNvbmZpZ0RhdGFDcm9zc3dvcmRNYXBOb2Rl\r\n            SW5mbxIKCgJJRBgCIAEoBRINCgVNYXBJZBgDIAEoBRIMCgRQb3NYGAQgASgF\r\n            EgwKBFBvc1kYBSABKAUSDgoGV29yZElkGAYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordMapNodeInfo), ConfigDataCrosswordMapNodeInfo.Parser, new string[5] { "ID", "MapId", "PosX", "PosY", "WordId" }, null, null, null)
		}));
	}
}
