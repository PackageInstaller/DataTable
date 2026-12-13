using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAppointDropInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAppointDropInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhQXBwb2ludERyb3BJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKjAgoZQ29uZmlnRGF0YUFwcG9pbnREcm9wSW5mbxIKCgJJ\n            RBgCIAEoBRJECgxQcm9wZXJ0eVR5cGUYAyABKA4yLi5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5BcHBvaW50QWN0b3JQcm9wZXJ0eVR5cGUSOwoMRHJvcEluZm9M\n            aXN0GAQgAygLMiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQXBwb2ludERyb3BQ\n            YWlyEkgKGU5vdmljZVNwZWVkUmV3YXJkSW5mb0xpc3QYBSADKAsyJS5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5BcHBvaW50RHJvcFBhaXISEgoKRHJvcElkU2hv\n            dxgGIAEoBRIZChFEZXNjcmlwdGlvblN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAppointDropInfo), ConfigDataAppointDropInfo.Parser, new string[6] { "ID", "PropertyType", "DropInfoList", "NoviceSpeedRewardInfoList", "DropIdShow", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
