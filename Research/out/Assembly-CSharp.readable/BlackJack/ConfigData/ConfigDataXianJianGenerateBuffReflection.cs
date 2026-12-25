using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXianJianGenerateBuffReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXianJianGenerateBuffReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhWGlhbkppYW5HZW5lcmF0ZUJ1ZmYucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIpEBCh5Db25maWdEYXRhWGlhbkppYW5HZW5lcmF0\r\n            ZUJ1ZmYSCgoCSUQYAiABKAUSRAoQQnVmZkdlbmVyYXRlTGlzdBgDIAMoCzIq\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlhpYW5KaWFuR2VuZXJhdGVCdWZmEg4K\r\n            BlNlY29uZBgEIAEoBRINCgVHcm91cBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGenerateBuff), ConfigDataXianJianGenerateBuff.Parser, new string[4] { "ID", "BuffGenerateList", "Second", "Group" }, null, null, null)
		}));
	}
}
