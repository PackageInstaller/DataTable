using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateCollectionBasicInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateCollectionBasicInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhVGVhcmxlc3NHYXRlQ29sbGVjdGlvbkJhc2ljSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXgopQ29uZmlnRGF0YVRlYXJs\r\n            ZXNzR2F0ZUNvbGxlY3Rpb25CYXNpY0luZm8SCgoCSUQYAiABKAUSEgoKQWN0\r\n            aXZpdHlJRBgDIAEoBRIRCglHcm91cExpc3QYBCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateCollectionBasicInfo), ConfigDataTearlessGateCollectionBasicInfo.Parser, new string[3] { "ID", "ActivityID", "GroupList" }, null, null, null)
		}));
	}
}
