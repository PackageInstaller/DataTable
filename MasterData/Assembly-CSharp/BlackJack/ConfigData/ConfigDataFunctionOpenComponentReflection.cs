using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFunctionOpenComponentReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFunctionOpenComponentReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhRnVuY3Rpb25PcGVuQ29tcG9uZW50LnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLRAQofQ29uZmlnRGF0YUZ1bmN0aW9uT3BlbkNv\n            bXBvbmVudBIKCgJJRBgCIAEoBRJAChBHYW1lRnVuY3Rpb25UeXBlGAMgASgO\n            MiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2FtZUZ1bmN0aW9uVHlwZRIUCgxH\n            dWlkZUdyb3VwSWQYBCABKAUSEAoISXNVbmxvY2sYBSABKAgSOAoITG9ja1R5\n            cGUYBiABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5GdW5jdGlvbkxvY2tU\n            eXBlYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFunctionOpenComponent), ConfigDataFunctionOpenComponent.Parser, new string[5] { "ID", "GameFunctionType", "GuideGroupId", "IsUnlock", "LockType" }, null, null, null)
		}));
	}
}
