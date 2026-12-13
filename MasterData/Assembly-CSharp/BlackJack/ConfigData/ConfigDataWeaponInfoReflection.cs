using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWeaponInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWeaponInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChpDb25maWdEYXRhV2VhcG9uSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\r\n            cHJvdG8ixgEKFENvbmZpZ0RhdGFXZWFwb25JbmZvEgoKAklEGAIgASgFEhAK\r\n            CFJlc1BhdGgxGAMgASgJEj4KC1NvY2tldFR5cGUxGAQgASgOMikuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQ2hhcmFjdGVyU29ja2V0VHlwZRIQCghSZXNQYXRo\r\n            MhgFIAEoCRI+CgtTb2NrZXRUeXBlMhgGIAEoDjIpLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNoYXJhY3RlclNvY2tldFR5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeaponInfo), ConfigDataWeaponInfo.Parser, new string[5] { "ID", "ResPath1", "SocketType1", "ResPath2", "SocketType2" }, null, null, null)
		}));
	}
}
