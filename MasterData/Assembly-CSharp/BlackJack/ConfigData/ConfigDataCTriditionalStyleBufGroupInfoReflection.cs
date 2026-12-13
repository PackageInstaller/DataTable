using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleBufGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleBufGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVCdWZHcm91cEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpgBCidDb25maWdEYXRhQ1RyaWRp\r\n            dGlvbmFsU3R5bGVCdWZHcm91cEluZm8SCgoCSUQYAiABKAUSDwoHQnVmTGlz\r\n            dBgDIAMoBRIZChFSZWxhdGVkQnVmR3JvdXBJZBgEIAEoBRIWCg5Jc1NwZWNp\r\n            YWxHcm91cBgFIAEoBRIdChVFeGNsdXNpdmVCdWZHcm91cExpc3QYBiADKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleBufGroupInfo), ConfigDataCTriditionalStyleBufGroupInfo.Parser, new string[5] { "ID", "BufList", "RelatedBufGroupId", "IsSpecialGroup", "ExclusiveBufGroupList" }, null, null, null)
		}));
	}
}
