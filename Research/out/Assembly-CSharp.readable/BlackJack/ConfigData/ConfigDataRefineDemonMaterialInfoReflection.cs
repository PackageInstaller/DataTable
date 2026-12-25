using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonMaterialInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonMaterialInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhUmVmaW5lRGVtb25NYXRlcmlhbEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIrwBCiFDb25maWdEYXRhUmVmaW5lRGVtb25N\r\n            YXRlcmlhbEluZm8SCgoCSUQYAiABKAUSOwoEVHlwZRgDIAEoDjItLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLlJlZmluZURlbW9uTWF0ZXJpYWxUeXBlEhMKC1Vu\r\n            bG9ja0V2ZW50GAQgASgFEhEKCUhlYWRJbWFnZRgFIAEoCRISCgpIZWFkSW1h\r\n            Z2UyGAYgASgJEhIKCk5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonMaterialInfo), ConfigDataRefineDemonMaterialInfo.Parser, new string[6] { "ID", "Type", "UnlockEvent", "HeadImage", "HeadImage2", "NameStrKey" }, null, null, null)
		}));
	}
}
