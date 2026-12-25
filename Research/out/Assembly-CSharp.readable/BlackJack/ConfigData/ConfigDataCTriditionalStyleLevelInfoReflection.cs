using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVMZXZlbEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIv8BCiRDb25maWdEYXRhQ1RyaWRpdGlv\r\n            bmFsU3R5bGVMZXZlbEluZm8SCgoCSUQYAiABKAUSQwoJTGV2ZWxUeXBlGAMg\r\n            ASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ1RyaWRpdGlvbmFsU3R5bGVM\r\n            ZXZlbFR5cGUSEgoKUHJlTGV2ZWxJZBgEIAEoBRIVCg1CYXR0bGVTY2VuZUlk\r\n            GAUgASgFEhcKD0ZpcnN0UGFzc0Ryb3BJZBgGIAEoBRITCgtXaW5NaW5TY29y\r\n            ZRgHIAEoBRIUCgxCdWZHcm91cExpc3QYCCADKAUSFwoPTGV2ZWxOYW1lU3Ry\r\n            S2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleLevelInfo), ConfigDataCTriditionalStyleLevelInfo.Parser, new string[8] { "ID", "LevelType", "PreLevelId", "BattleSceneId", "FirstPassDropId", "WinMinScore", "BufGroupList", "LevelNameStrKey" }, null, null, null)
		}));
	}
}
