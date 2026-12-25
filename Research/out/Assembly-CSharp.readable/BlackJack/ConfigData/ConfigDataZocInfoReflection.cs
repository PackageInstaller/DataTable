using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataZocInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataZocInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdDb25maWdEYXRhWm9jSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\r\n            dG8iqgEKEUNvbmZpZ0RhdGFab2NJbmZvEgoKAklEGAIgASgFEisKBFR5cGUY\r\n            AyABKA4yHS5CbGFja0phY2suQ29uZmlnRGF0YS5ab2NUeXBlEhAKCERlc2Ny\r\n            aWJlGAQgASgJEhsKE1ZhbGlkVGFyZ2V0RmlsdGVySWQYBSABKAUSHQoVQ29z\r\n            dEFkZEZvclZhbGlkVGFyZ2V0GAYgASgFEg4KBlBhcmFtcxgHIAMoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataZocInfo), ConfigDataZocInfo.Parser, new string[6] { "ID", "Type", "Describe", "ValidTargetFilterId", "CostAddForValidTarget", "Params" }, null, null, null)
		}));
	}
}
