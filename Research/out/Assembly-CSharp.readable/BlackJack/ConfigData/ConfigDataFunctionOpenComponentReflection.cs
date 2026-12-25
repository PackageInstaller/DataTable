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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRnVuY3Rpb25PcGVuQ29tcG9uZW50LnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLRAQofQ29uZmlnRGF0YUZ1bmN0aW9uT3BlbkNv\r\n            bXBvbmVudBIKCgJJRBgCIAEoBRJAChBHYW1lRnVuY3Rpb25UeXBlGAMgASgO\r\n            MiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2FtZUZ1bmN0aW9uVHlwZRIUCgxH\r\n            dWlkZUdyb3VwSWQYBCABKAUSEAoISXNVbmxvY2sYBSABKAgSOAoITG9ja1R5\r\n            cGUYBiABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5GdW5jdGlvbkxvY2tU\r\n            eXBlYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFunctionOpenComponent), ConfigDataFunctionOpenComponent.Parser, new string[5] { "ID", "GameFunctionType", "GuideGroupId", "IsUnlock", "LockType" }, null, null, null)
		}));
	}
}
