using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHeadFrameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHeadFrameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhSGVhZEZyYW1lSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i0wEKF0NvbmZpZ0RhdGFIZWFkRnJhbWVJbmZvEgoKAklEGAIg\r\n            ASgFEg4KBlNvcnRJRBgDIAEoBRIUCgxSZXNvdXJjZVBhdGgYBCABKAkSDAoE\r\n            UmFuaxgFIAEoBRIOCgZJc0hpZGUYBiABKAgSGQoRUGVha0FyZW5hU2Vhc29u\r\n            SWQYByABKAUSDwoHR3JvdXBJZBgIIAEoBRISCgpOYW1lU3RyS2V5GAkgASgJ\r\n            EhIKCkRlc2NTdHJLZXkYCiABKAkSFAoMU291cmNlU3RyS2V5GAsgASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHeadFrameInfo), ConfigDataHeadFrameInfo.Parser, new string[10] { "ID", "SortID", "ResourcePath", "Rank", "IsHide", "PeakArenaSeasonId", "GroupId", "NameStrKey", "DescStrKey", "SourceStrKey" }, null, null, null)
		}));
	}
}
