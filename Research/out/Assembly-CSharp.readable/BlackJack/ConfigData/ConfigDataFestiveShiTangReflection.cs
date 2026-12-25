using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFestiveShiTangReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFestiveShiTangReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhRmVzdGl2ZVNoaVRhbmcucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIqkBChhDb25maWdEYXRhRmVzdGl2ZVNoaVRhbmcSCgoCSUQY\r\n            AiABKAUSOAoJQWN0b3JMaXN0GAMgAygLMiUuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuU2hlbk1vQWN0b3JJbmZvEhIKCk5hbWVTdHJLZXkYBCABKAkSGQoRUGFn\r\n            ZUNvbnRlbnRTdHJLZXkYBSABKAkSGAoQUGFnZUJvdHRvbVN0cktleRgGIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveShiTang), ConfigDataFestiveShiTang.Parser, new string[5] { "ID", "ActorList", "NameStrKey", "PageContentStrKey", "PageBottomStrKey" }, null, null, null)
		}));
	}
}
