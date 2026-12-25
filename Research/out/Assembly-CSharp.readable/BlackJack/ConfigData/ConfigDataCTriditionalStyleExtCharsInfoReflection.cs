using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleExtCharsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleExtCharsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFeHRDaGFyc0luZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIs4BCidDb25maWdEYXRhQ1RyaWRp\r\n            dGlvbmFsU3R5bGVFeHRDaGFyc0luZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJ\r\n            ZBgDIAEoBRIOCgZDaGFySWQYBCABKAUSGAoQQ2hhckJ1Zkdyb3VwTGlzdBgF\r\n            IAMoBRJECg5DaGFyQXNzaXN0TGlzdBgGIAMoCzIsLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkJhdHRsZUFzc2lzdFRhcmdldEluZm8SFgoOQnVmZkRlc2NTdHJL\r\n            ZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleExtCharsInfo), ConfigDataCTriditionalStyleExtCharsInfo.Parser, new string[6] { "ID", "GroupId", "CharId", "CharBufGroupList", "CharAssistList", "BuffDescStrKey" }, null, null, null)
		}));
	}
}
