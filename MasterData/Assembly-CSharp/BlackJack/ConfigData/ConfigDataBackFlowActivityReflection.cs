using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowActivityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowActivityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQmFja0Zsb3dBY3Rpdml0eS5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ixgIKGkNvbmZpZ0RhdGFCYWNrRmxvd0FjdGl2aXR5EgoK\r\n            AklEGAIgASgFEhIKCkJhY2tGbG93SUQYAyABKAUSDQoFT3JkZXIYBCABKAUS\r\n            RAoSQWN0aXZpdHlDbGllbnRUeXBlGAUgASgOMiguQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuQmFja0Zsb3dDbGllbnRUeXBlEjgKDEFjdGl2aXR5VHlwZRgGIAEo\r\n            DjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkJhY2tGbG93VHlwZRJFChhPcGVy\r\n            YXRpb25hbEFjdGl2aXR5UGFybXMYByADKAsyIy5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5BY3Rpdml0eVBhcmFtEg4KBlJld2FyZBgIIAMoBRINCgVJbWFnZRgJ\r\n            IAEoCRITCgtUaXRsZVN0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowActivity), ConfigDataBackFlowActivity.Parser, new string[9] { "ID", "BackFlowID", "Order", "ActivityClientType", "ActivityType", "OperationalActivityParms", "Reward", "Image", "TitleStrKey" }, null, null, null)
		}));
	}
}
