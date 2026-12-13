using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrushingBlowBufReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrushingBlowBufReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhQ3J1c2hpbmdCbG93QnVmLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byJKChlDb25maWdEYXRhQ3J1c2hpbmdCbG93QnVmEgoKAklE\n            GAIgASgFEhEKCUxldmVsRGlmZhgDIAEoBRIOCgZCdWZmSUQYBCABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrushingBlowBuf), ConfigDataCrushingBlowBuf.Parser, new string[3] { "ID", "LevelDiff", "BuffID" }, null, null, null)
		}));
	}
}
