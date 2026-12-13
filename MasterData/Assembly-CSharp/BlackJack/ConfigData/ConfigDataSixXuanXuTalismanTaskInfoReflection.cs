using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuTalismanTaskInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuTalismanTaskInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhU2l4WHVhblh1VGFsaXNtYW5UYXNrSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iiwIKI0NvbmZpZ0RhdGFTaXhYdWFuWHVU\n            YWxpc21hblRhc2tJbmZvEgoKAklEGAIgASgFEjgKCFRhc2tUeXBlGAMgASgO\n            MiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVGFsaXNtYW5UYXNrVHlwZRIOCgZQ\n            YXJhbXMYBCADKAUSRgoNUHJvZ3Jlc3NTY29wZRgFIAEoDjIvLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLlRhbGlzbWFuVGFza1Byb2dyZXNzU2NvcGUSRgoNUmVz\n            dG9yZVRpbWluZxgGIAEoDjIvLkJsYWNrSmFjay5Db25maWdEYXRhLlRhbGlz\n            bWFuVGFza1Jlc3RvcmVUaW1pbmdiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuTalismanTaskInfo), ConfigDataSixXuanXuTalismanTaskInfo.Parser, new string[5] { "ID", "TaskType", "Params", "ProgressScope", "RestoreTiming" }, null, null, null)
		}));
	}
}
