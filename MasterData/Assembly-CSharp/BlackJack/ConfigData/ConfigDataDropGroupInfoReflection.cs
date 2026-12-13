using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDropGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDropGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhRHJvcEdyb3VwSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8iiAEKF0NvbmZpZ0RhdGFEcm9wR3JvdXBJbmZvEgoKAklEGAIg\n            ASgFEhUKDVJhbmRvbURyb3BJZHMYAyADKAUSFwoPQ29uc3RhbnREcm9wSWRz\n            GAQgAygFEjEKCVNob3dJdGVtcxgFIAMoCzIeLkJsYWNrSmFjay5Db25maWdE\n            YXRhLkl0ZW1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDropGroupInfo), ConfigDataDropGroupInfo.Parser, new string[4] { "ID", "RandomDropIds", "ConstantDropIds", "ShowItems" }, null, null, null)
		}));
	}
}
