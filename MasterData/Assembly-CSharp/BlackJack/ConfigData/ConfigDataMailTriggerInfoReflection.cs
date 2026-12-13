using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMailTriggerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMailTriggerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhTWFpbFRyaWdnZXJJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKKAQoZQ29uZmlnRGF0YU1haWxUcmlnZ2VySW5mbxIKCgJJ\r\n            RBgCIAEoBRI6CgtUcmlnZ2VyVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLk1haWxUcmlnZ2VyVHlwZRIVCg1UcmlnZ2VyUGFyYW1zGAQgAygF\r\n            Eg4KBk1haWxJZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMailTriggerInfo), ConfigDataMailTriggerInfo.Parser, new string[4] { "ID", "TriggerType", "TriggerParams", "MailId" }, null, null, null)
		}));
	}
}
