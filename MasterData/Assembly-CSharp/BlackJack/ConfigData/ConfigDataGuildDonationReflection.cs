using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildDonationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildDonationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhR3VpbGREb25hdGlvbi5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iXQoXQ29uZmlnRGF0YUd1aWxkRG9uYXRpb24SCgoCSUQYAiAB\r\n            KAUSNgoKR2V0RXhwTGlzdBgDIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkRvbmF0aW9uRGF0YWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildDonation), ConfigDataGuildDonation.Parser, new string[2] { "ID", "GetExpList" }, null, null, null)
		}));
	}
}
