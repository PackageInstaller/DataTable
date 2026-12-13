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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhTmFtZXBsYXRlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8i5gEKF0NvbmZpZ0RhdGFOYW1lcGxhdGVJbmZvEgoKAklEGAIg\n            ASgFEg4KBlNvcnRJRBgDIAEoBRIUCgxSZXNvdXJjZVBhdGgYBCABKAkSDgoG\n            SXNIaWRlGAUgASgIEhAKCFNlYXNvbklkGAYgASgFEhEKCVN0YXJ0VGltZRgH\n            IAEoCRIPCgdFbmRUaW1lGAggASgJEhUKDVRpbWVvdXRNYWlsSWQYCSABKAUS\n            EgoKTmFtZVN0cktleRgKIAEoCRISCgpEZXNjU3RyS2V5GAsgASgJEhQKDFNv\n            dXJjZVN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
