using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForcePropertiesPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForcePropertiesPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhSW5uZXJGb3JjZVByb3BlcnRpZXNQb2ludEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIo4CCidDb25maWdEYXRhSW5uZXJG\r\n            b3JjZVByb3BlcnRpZXNQb2ludEluZm8SCgoCSUQYAiABKAUSLAoGUmFyaXR5\r\n            GAMgASgOMhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUmFyaXR5Eg4KBldlaWdo\r\n            dBgEIAEoBRI8CgpQcm9wZXJ0aWVzGAUgAygLMiguQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuQ29tbW9uUHJvcGVydHlJbmZvEhcKD0lubmVyRm9yY2VQb2ludBgG\r\n            IAEoBRIZChFTdWNjZXNzUGVyY2VudGFnZRgHIAEoBRIZChFGYWlsQWRkUGVy\r\n            Y2VudGFnZRgIIAEoBRIMCgRJY29uGAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForcePropertiesPointInfo), ConfigDataInnerForcePropertiesPointInfo.Parser, new string[8] { "ID", "Rarity", "Weight", "Properties", "InnerForcePoint", "SuccessPercentage", "FailAddPercentage", "Icon" }, null, null, null)
		}));
	}
}
