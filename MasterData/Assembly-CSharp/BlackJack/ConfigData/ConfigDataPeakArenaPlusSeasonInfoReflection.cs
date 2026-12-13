using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaPlusSeasonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaPlusSeasonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhUGVha0FyZW5hUGx1c1NlYXNvbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIlgKIUNvbmZpZ0RhdGFQZWFrQXJlbmFQbHVz\r\n            U2Vhc29uSW5mbxIKCgJJRBgCIAEoBRITCgtQbHVzVGFza0lkcxgDIAMoBRIS\r\n            CgpQbHVzTWFpbElkGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaPlusSeasonInfo), ConfigDataPeakArenaPlusSeasonInfo.Parser, new string[3] { "ID", "PlusTaskIds", "PlusMailId" }, null, null, null)
		}));
	}
}
