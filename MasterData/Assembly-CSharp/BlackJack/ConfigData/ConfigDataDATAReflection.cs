using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDATAReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDATAReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChRDb25maWdEYXRhREFUQS5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEa\r\n            FkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i\r\n            SgoOQ29uZmlnRGF0YURBVEESCgoCSUQYAiABKAUSEQoJTGV2ZWxMaXN0GAMg\r\n            AygFEhkKEURlc2NyaXB0aW9uU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDATA), ConfigDataDATA.Parser, new string[3] { "ID", "LevelList", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
