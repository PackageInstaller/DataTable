using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGroundBufConvertRuleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGroundBufConvertRuleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhR3JvdW5kQnVmQ29udmVydFJ1bGUucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIlgKHkNvbmZpZ0RhdGFHcm91bmRCdWZDb252ZXJ0\r\n            UnVsZRIKCgJJRBgCIAEoBRIUCgxPbGRHcm91bmRCdWYYAyADKAUSFAoMTmV3\r\n            R3JvdW5kQnVmGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGroundBufConvertRule), ConfigDataGroundBufConvertRule.Parser, new string[3] { "ID", "OldGroundBuf", "NewGroundBuf" }, null, null, null)
		}));
	}
}
