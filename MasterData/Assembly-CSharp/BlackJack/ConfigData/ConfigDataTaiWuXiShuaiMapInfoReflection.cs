using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhVGFpV3VYaVNodWFpTWFwSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8itQEKHUNvbmZpZ0RhdGFUYWlXdVhpU2h1YWlNYXBJ\r\n            bmZvEgoKAklEGAIgASgFEhQKDENhdGNoTm9kZUlkcxgDIAMoBRIUCgxPdGhl\r\n            ck5vZGVJZHMYBCADKAUSQAoTVW5sb2NrQ29uZGl0aW9uTGlzdBgFIAMoCzIj\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SGgoSTGlua2Fn\r\n            ZU1hcENsaWVudElkGAYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiMapInfo), ConfigDataTaiWuXiShuaiMapInfo.Parser, new string[5] { "ID", "CatchNodeIds", "OtherNodeIds", "UnlockConditionList", "LinkageMapClientId" }, null, null, null)
		}));
	}
}
