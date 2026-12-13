using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaInfoUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaInfoUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhVW5yZWFsU2VhSW5mb1VJQ29tcGxlbWVudC5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iegojQ29uZmlnRGF0YVVucmVhbFNlYUlu\r\n            Zm9VSUNvbXBsZW1lbnQSCgoCSUQYAiABKAUSEQoJQ292ZXJJY29uGAMgASgJ\r\n            EhkKEUNvdmVyVGl0bGUxU3RyS2V5GAQgASgJEhkKEUNvdmVyVGl0bGUyU3Ry\r\n            S2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaInfoUIComplement), ConfigDataUnrealSeaInfoUIComplement.Parser, new string[4] { "ID", "CoverIcon", "CoverTitle1StrKey", "CoverTitle2StrKey" }, null, null, null)
		}));
	}
}
