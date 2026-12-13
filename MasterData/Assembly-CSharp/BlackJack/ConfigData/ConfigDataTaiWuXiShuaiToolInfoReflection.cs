using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiToolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiToolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVGFpV3VYaVNodWFpVG9vbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIuABCh5Db25maWdEYXRhVGFpV3VYaVNodWFpVG9v\r\n            bEluZm8SCgoCSUQYAiABKAUSQAoLVG9vbEVmZmVjdHMYAyADKAsyKy5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5UYWlXdVhTVG9vbEVmZmVjdEluZm8SFQoNQ29z\r\n            dEl0ZW1Db3VudBgEIAEoBRIXCg9MaW1pdFBlclNlc3Npb24YBSABKAUSEAoI\r\n            VG9vbEljb24YBiABKAkSFgoOVG9vbE5hbWVTdHJLZXkYByABKAkSFgoOVG9v\r\n            bERlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiToolInfo), ConfigDataTaiWuXiShuaiToolInfo.Parser, new string[7] { "ID", "ToolEffects", "CostItemCount", "LimitPerSession", "ToolIcon", "ToolNameStrKey", "ToolDescStrKey" }, null, null, null)
		}));
	}
}
