using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBufRangeToFormReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBufRangeToFormReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhQnVmUmFuZ2VUb0Zvcm0ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIl0KGENvbmZpZ0RhdGFCdWZSYW5nZVRvRm9ybRIKCgJJRBgC\n            IAEoBRI1CghGb3JtVHlwZRgDIAEoDjIjLkJsYWNrSmFjay5Db25maWdEYXRh\n            LlNraWxsRm9ybVR5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBufRangeToForm), ConfigDataBufRangeToForm.Parser, new string[2] { "ID", "FormType" }, null, null, null)
		}));
	}
}
