using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaBloodTitleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaBloodTitleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhUGVha0FyZW5hQmxvb2RUaXRsZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIoYBCiFDb25maWdEYXRhUGVha0FyZW5hQmxv\r\n            b2RUaXRsZUluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJRBgDIAEoBRINCgVM\r\n            ZXZlbBgEIAEoBRIXCg9OZWVkRWxpdGVQb2ludHMYBSABKAUSDAoESWNvbhgG\r\n            IAEoCRIOCgZJdGVtSWQYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaBloodTitleInfo), ConfigDataPeakArenaBloodTitleInfo.Parser, new string[6] { "ID", "GroupID", "Level", "NeedElitePoints", "Icon", "ItemId" }, null, null, null)
		}));
	}
}
