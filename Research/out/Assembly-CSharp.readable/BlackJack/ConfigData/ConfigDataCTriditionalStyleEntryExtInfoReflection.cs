using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleEntryExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleEntryExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFbnRyeUV4dEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIq0BCidDb25maWdEYXRhQ1RyaWRp\r\n            dGlvbmFsU3R5bGVFbnRyeUV4dEluZm8SCgoCSUQYAiABKAUSFQoNSW5pdEFz\r\n            c2lzdElkcxgDIAMoBRITCgtDaGFyR3JvdXBJZBgEIAEoBRIZChFSYW5rUmV3\r\n            YXJkR3JvdXBJZBgFIAEoBRIZChFDaGFyQnVmR3JvdXBMaW1pdBgGIAEoBRIU\r\n            CgxJbml0QnVmQ291bnQYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleEntryExtInfo), ConfigDataCTriditionalStyleEntryExtInfo.Parser, new string[6] { "ID", "InitAssistIds", "CharGroupId", "RankRewardGroupId", "CharBufGroupLimit", "InitBufCount" }, null, null, null)
		}));
	}
}
