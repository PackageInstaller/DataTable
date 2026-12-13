using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEquipSeparatorTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEquipSeparatorTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhRXF1aXBTZXBhcmF0b3JUeXBlSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8i9wIKIENvbmZpZ0RhdGFFcXVpcFNlcGFyYXRv\n            clR5cGVJbmZvEgoKAklEGAIgASgFEhAKCFNhdmVUeXBlGAMgASgFEhIKCkNo\n            YXJLb25nRnUYBCABKAUSQwoMQWN0aXZpdHlUeXBlGAUgASgOMi0uQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5cGUSGQoRRm9y\n            ZXZlckluQWN0aXZpdHkYBiABKAUSEwoLQWN0aXZpdHlJZHMYByADKAUSQQoR\n            Q3VzdG9taXplZEZ1blR5cGUYCCABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0\n            YS5HYW1lRnVuY3Rpb25UeXBlEhcKD0N1c3RvbWl6ZWRQYXJhbRgJIAEoBRI8\n            CgxHYW1lRnVuY3Rpb24YCiABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5H\n            YW1lRnVuY3Rpb25UeXBlEhIKCk5hbWVTdHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEquipSeparatorTypeInfo), ConfigDataEquipSeparatorTypeInfo.Parser, new string[10] { "ID", "SaveType", "CharKongFu", "ActivityType", "ForeverInActivity", "ActivityIds", "CustomizedFunType", "CustomizedParam", "GameFunction", "NameStrKey" }, null, null, null)
		}));
	}
}
