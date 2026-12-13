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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChdDb25maWdEYXRhWm9jSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\n            dG8iqgEKEUNvbmZpZ0RhdGFab2NJbmZvEgoKAklEGAIgASgFEisKBFR5cGUY\n            AyABKA4yHS5CbGFja0phY2suQ29uZmlnRGF0YS5ab2NUeXBlEhAKCERlc2Ny\n            aWJlGAQgASgJEhsKE1ZhbGlkVGFyZ2V0RmlsdGVySWQYBSABKAUSHQoVQ29z\n            dEFkZEZvclZhbGlkVGFyZ2V0GAYgASgFEg4KBlBhcmFtcxgHIAMoBWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataZocInfo), ConfigDataZocInfo.Parser, new string[6] { "ID", "Type", "Describe", "ValidTargetFilterId", "CostAddForValidTarget", "Params" }, null, null, null)
		}));
	}
}
