using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOperationalActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOperationalActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhT3BlcmF0aW9uYWxBY3Rpdml0eUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIpUGCiFDb25maWdEYXRhT3BlcmF0aW9uYWxB\r\n            Y3Rpdml0eUluZm8SCgoCSUQYAiABKAUSQwoMQWN0aXZpdHlUeXBlGAMgASgO\r\n            Mi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5\r\n            cGUSSQoSQWN0aXZpdHlDbGllbnRUeXBlGAQgASgOMi0uQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5cGUSSQoPQWN0aXZpdHlC\r\n            aWdUeXBlGAUgASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9u\r\n            YWxBY3Rpdml0eUJpZ1R5cGUSRQoYT3BlcmF0aW9uYWxBY3Rpdml0eVBhcm1z\r\n            GAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0aXZpdHlQYXJhbRIO\r\n            CgZSZXdhcmQYByADKAUSDgoGU29ydElEGAggASgFEhcKD1Nob3dQbGF5ZXJM\r\n            ZXZlbBgJIAEoBRISCgpQYW5lbFBhcmFtGAogASgFEg0KBUltYWdlGAsgASgJ\r\n            EhgKEEFkdmVydGlzaW5nSW1hZ2UYDCABKAkSFAoMSm9pblBsYXRmb3JtGA0g\r\n            AygJEhcKD05vdE9wZW5QbGF0Zm9ybRgOIAMoCRJPCg5BY3Rpdml0aW9uVHlw\r\n            ZRgPIAEoDjI3LkJsYWNrSmFjay5Db25maWdEYXRhLk9wZXJhdGlvbmFsQWN0\r\n            aXZpdHlBY3Rpdml0aW9uVHlwZRIYChBBY3Rpdml0aW9uUGFyYW0xGBAgASgF\r\n            EhgKEEFjdGl2aXRpb25QYXJhbTIYESABKAUSEgoKSXNSZXNpZGVudBgSIAEo\r\n            CBI6ChJSZXNpZGVudFVubG9ja0l0ZW0YEyADKAsyHi5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5JdGVtSW5mbxITCgtUaXRsZVN0cktleRgUIAEoCRIVCg1Db250\r\n            ZW50U3RyS2V5GBUgASgJEhwKFFJlc2lkZW50UmV3YXJkU3RyS2V5GBYgASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOperationalActivityInfo), ConfigDataOperationalActivityInfo.Parser, new string[21]
			{
				"ID", "ActivityType", "ActivityClientType", "ActivityBigType", "OperationalActivityParms", "Reward", "SortID", "ShowPlayerLevel", "PanelParam", "Image",
				"AdvertisingImage", "JoinPlatform", "NotOpenPlatform", "ActivitionType", "ActivitionParam1", "ActivitionParam2", "IsResident", "ResidentUnlockItem", "TitleStrKey", "ContentStrKey",
				"ResidentRewardStrKey"
			}, null, null, null)
		}));
	}
}
