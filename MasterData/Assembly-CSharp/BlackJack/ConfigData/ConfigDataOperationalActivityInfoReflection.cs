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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhT3BlcmF0aW9uYWxBY3Rpdml0eUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIpUGCiFDb25maWdEYXRhT3BlcmF0aW9uYWxB\n            Y3Rpdml0eUluZm8SCgoCSUQYAiABKAUSQwoMQWN0aXZpdHlUeXBlGAMgASgO\n            Mi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5\n            cGUSSQoSQWN0aXZpdHlDbGllbnRUeXBlGAQgASgOMi0uQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rpdml0eVR5cGUSSQoPQWN0aXZpdHlC\n            aWdUeXBlGAUgASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9u\n            YWxBY3Rpdml0eUJpZ1R5cGUSRQoYT3BlcmF0aW9uYWxBY3Rpdml0eVBhcm1z\n            GAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0aXZpdHlQYXJhbRIO\n            CgZSZXdhcmQYByADKAUSDgoGU29ydElEGAggASgFEhcKD1Nob3dQbGF5ZXJM\n            ZXZlbBgJIAEoBRISCgpQYW5lbFBhcmFtGAogASgFEg0KBUltYWdlGAsgASgJ\n            EhgKEEFkdmVydGlzaW5nSW1hZ2UYDCABKAkSFAoMSm9pblBsYXRmb3JtGA0g\n            AygJEhcKD05vdE9wZW5QbGF0Zm9ybRgOIAMoCRJPCg5BY3Rpdml0aW9uVHlw\n            ZRgPIAEoDjI3LkJsYWNrSmFjay5Db25maWdEYXRhLk9wZXJhdGlvbmFsQWN0\n            aXZpdHlBY3Rpdml0aW9uVHlwZRIYChBBY3Rpdml0aW9uUGFyYW0xGBAgASgF\n            EhgKEEFjdGl2aXRpb25QYXJhbTIYESABKAUSEgoKSXNSZXNpZGVudBgSIAEo\n            CBI6ChJSZXNpZGVudFVubG9ja0l0ZW0YEyADKAsyHi5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5JdGVtSW5mbxITCgtUaXRsZVN0cktleRgUIAEoCRIVCg1Db250\n            ZW50U3RyS2V5GBUgASgJEhwKFFJlc2lkZW50UmV3YXJkU3RyS2V5GBYgASgJ\n            YgZwcm90bzM="), new FileDescriptor[2]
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
