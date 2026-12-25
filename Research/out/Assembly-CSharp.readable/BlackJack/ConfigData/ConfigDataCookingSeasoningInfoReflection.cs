using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCookingSeasoningInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCookingSeasoningInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQ29va2luZ1NlYXNvbmluZ0luZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIpQBCh5Db25maWdEYXRhQ29va2luZ1NlYXNvbmlu\r\n            Z0luZm8SCgoCSUQYAiABKAUSGwoTU2lsaG91ZXR0ZUltYWdlUGF0aBgDIAEo\r\n            CRIaChJTZWFzb25pbmdJbWFnZVBhdGgYBCABKAkSFAoMSW5pdGlhbFNwZWVk\r\n            GAUgASgFEhcKD1NlYXNvblNwaW5lUGF0aBgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCookingSeasoningInfo), ConfigDataCookingSeasoningInfo.Parser, new string[5] { "ID", "SilhouetteImagePath", "SeasoningImagePath", "InitialSpeed", "SeasonSpinePath" }, null, null, null)
		}));
	}
}
