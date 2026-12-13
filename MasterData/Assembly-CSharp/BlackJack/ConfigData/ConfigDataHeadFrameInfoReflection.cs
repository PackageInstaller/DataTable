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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhSGVhZEZyYW1lSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8i0wEKF0NvbmZpZ0RhdGFIZWFkRnJhbWVJbmZvEgoKAklEGAIg\n            ASgFEg4KBlNvcnRJRBgDIAEoBRIUCgxSZXNvdXJjZVBhdGgYBCABKAkSDAoE\n            UmFuaxgFIAEoBRIOCgZJc0hpZGUYBiABKAgSGQoRUGVha0FyZW5hU2Vhc29u\n            SWQYByABKAUSDwoHR3JvdXBJZBgIIAEoBRISCgpOYW1lU3RyS2V5GAkgASgJ\n            EhIKCkRlc2NTdHJLZXkYCiABKAkSFAoMU291cmNlU3RyS2V5GAsgASgJYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHeadFrameInfo), ConfigDataHeadFrameInfo.Parser, new string[10] { "ID", "SortID", "ResourcePath", "Rank", "IsHide", "PeakArenaSeasonId", "GroupId", "NameStrKey", "DescStrKey", "SourceStrKey" }, null, null, null)
		}));
	}
}
