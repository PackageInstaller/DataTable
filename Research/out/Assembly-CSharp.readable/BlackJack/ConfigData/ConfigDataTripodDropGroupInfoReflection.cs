using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTripodDropGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTripodDropGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhVHJpcG9kRHJvcEdyb3VwSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iaQodQ29uZmlnRGF0YVRyaXBvZERyb3BHcm91cElu\r\n            Zm8SCgoCSUQYAiABKAUSFAoMTm9ybWFsRHJvcElkGAMgASgFEhIKCkJlc3RE\r\n            cm9wSWQYBCABKAUSEgoKTmFtZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTripodDropGroupInfo), ConfigDataTripodDropGroupInfo.Parser, new string[4] { "ID", "NormalDropId", "BestDropId", "NameStrKey" }, null, null, null)
		}));
	}
}
