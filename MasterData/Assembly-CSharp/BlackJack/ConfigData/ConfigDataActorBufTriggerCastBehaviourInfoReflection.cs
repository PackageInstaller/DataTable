using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorBufTriggerCastBehaviourInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorBufTriggerCastBehaviourInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhQWN0b3JCdWZUcmlnZ2VyQ2FzdEJlaGF2aW91ckluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIm0KKkNvbmZpZ0RhdGFBY3Rv\r\n            ckJ1ZlRyaWdnZXJDYXN0QmVoYXZpb3VySW5mbxIKCgJJRBgCIAEoBRIzCghG\r\n            dW5jVHlwZRgDIAEoDjIhLkJsYWNrSmFjay5Db25maWdEYXRhLkJ1ZkZ1bmNU\r\n            eXBlYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorBufTriggerCastBehaviourInfo), ConfigDataActorBufTriggerCastBehaviourInfo.Parser, new string[2] { "ID", "FuncType" }, null, null, null)
		}));
	}
}
