using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHeadFramePeakArenaFixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHeadFramePeakArenaFixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhSGVhZEZyYW1lUGVha0FyZW5hRml4SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ijgEKI0NvbmZpZ0RhdGFIZWFkRnJhbWVQ\r\n            ZWFrQXJlbmFGaXhJbmZvEgoKAklEGAIgASgFEhkKEVBlYWtBcmVuYVNlYXNv\r\n            bklkGAMgASgFEkAKEFJhbmsySGVhZEZyYW1lSWQYBCADKAsyJi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5IZWFkRnJhbWVSYW5rMklkYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHeadFramePeakArenaFixInfo), ConfigDataHeadFramePeakArenaFixInfo.Parser, new string[3] { "ID", "PeakArenaSeasonId", "Rank2HeadFrameId" }, null, null, null)
		}));
	}
}
