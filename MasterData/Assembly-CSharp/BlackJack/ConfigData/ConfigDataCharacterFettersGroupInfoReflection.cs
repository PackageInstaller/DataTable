using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterFettersGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterFettersGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQ2hhcmFjdGVyRmV0dGVyc0dyb3VwSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iywEKI0NvbmZpZ0RhdGFDaGFyYWN0ZXJG\n            ZXR0ZXJzR3JvdXBJbmZvEgoKAklEGAIgASgFEhIKCkNoYXJhY3RlcnMYAyAD\n            KAUSQQoNQ29uZGl0aW9uSW5mbxgEIAMoCzIqLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkZldHRlcnNDb25kaXRpb25JbmZvEhIKCk5hbWVTdHJLZXkYBSABKAkS\n            EgoKRGVzY1N0cktleRgGIAEoCRIZChFHcm91cFBvZXRyeVN0cktleRgHIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterFettersGroupInfo), ConfigDataCharacterFettersGroupInfo.Parser, new string[6] { "ID", "Characters", "ConditionInfo", "NameStrKey", "DescStrKey", "GroupPoetryStrKey" }, null, null, null)
		}));
	}
}
