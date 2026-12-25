using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataNameplateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataNameplateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhTmFtZXBsYXRlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i5gEKF0NvbmZpZ0RhdGFOYW1lcGxhdGVJbmZvEgoKAklEGAIg\r\n            ASgFEg4KBlNvcnRJRBgDIAEoBRIUCgxSZXNvdXJjZVBhdGgYBCABKAkSDgoG\r\n            SXNIaWRlGAUgASgIEhAKCFNlYXNvbklkGAYgASgFEhEKCVN0YXJ0VGltZRgH\r\n            IAEoCRIPCgdFbmRUaW1lGAggASgJEhUKDVRpbWVvdXRNYWlsSWQYCSABKAUS\r\n            EgoKTmFtZVN0cktleRgKIAEoCRISCgpEZXNjU3RyS2V5GAsgASgJEhQKDFNv\r\n            dXJjZVN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataNameplateInfo), ConfigDataNameplateInfo.Parser, new string[11]
			{
				"ID", "SortID", "ResourcePath", "IsHide", "SeasonId", "StartTime", "EndTime", "TimeoutMailId", "NameStrKey", "DescStrKey",
				"SourceStrKey"
			}, null, null, null)
		}));
	}
}
