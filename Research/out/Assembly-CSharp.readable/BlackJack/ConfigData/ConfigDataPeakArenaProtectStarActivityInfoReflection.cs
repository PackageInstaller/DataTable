using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaProtectStarActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaProtectStarActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhUGVha0FyZW5hUHJvdGVjdFN0YXJBY3Rpdml0eUluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIo4BCipDb25maWdEYXRhUGVh\r\n            a0FyZW5hUHJvdGVjdFN0YXJBY3Rpdml0eUluZm8SCgoCSUQYAiABKAUSEAoI\r\n            TWluR3JhZGUYAyABKAUSEAoITWF4R3JhZGUYBCABKAUSGQoRUHJvdGVjdENv\r\n            dW50RGFpbHkYBSABKAUSFQoNUHJvdGVjdEl0ZW1JRBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaProtectStarActivityInfo), ConfigDataPeakArenaProtectStarActivityInfo.Parser, new string[5] { "ID", "MinGrade", "MaxGrade", "ProtectCountDaily", "ProtectItemID" }, null, null, null)
		}));
	}
}
