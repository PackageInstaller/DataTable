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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFeHRDaGFyc0luZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIs4BCidDb25maWdEYXRhQ1RyaWRp\n            dGlvbmFsU3R5bGVFeHRDaGFyc0luZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJ\n            ZBgDIAEoBRIOCgZDaGFySWQYBCABKAUSGAoQQ2hhckJ1Zkdyb3VwTGlzdBgF\n            IAMoBRJECg5DaGFyQXNzaXN0TGlzdBgGIAMoCzIsLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkJhdHRsZUFzc2lzdFRhcmdldEluZm8SFgoOQnVmZkRlc2NTdHJL\n            ZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleExtCharsInfo), ConfigDataCTriditionalStyleExtCharsInfo.Parser, new string[6] { "ID", "GroupId", "CharId", "CharBufGroupList", "CharAssistList", "BuffDescStrKey" }, null, null, null)
		}));
	}
}
