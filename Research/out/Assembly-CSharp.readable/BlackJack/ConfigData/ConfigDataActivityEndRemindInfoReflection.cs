using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityEndRemindInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityEndRemindInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQWN0aXZpdHlFbmRSZW1pbmRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJpCh9Db25maWdEYXRhQWN0aXZpdHlFbmRSZW1p\r\n            bmRJbmZvEgoKAklEGAIgASgFEhEKCUJlZ2luVGltZRgDIAEoBRIPCgdFbmRU\r\n            aW1lGAQgASgFEhYKDk1haWxUZW1wbGF0ZUlkGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityEndRemindInfo), ConfigDataActivityEndRemindInfo.Parser, new string[4] { "ID", "BeginTime", "EndTime", "MailTemplateId" }, null, null, null)
		}));
	}
}
