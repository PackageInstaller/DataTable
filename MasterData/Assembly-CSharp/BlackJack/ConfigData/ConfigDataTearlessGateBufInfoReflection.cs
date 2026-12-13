using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhVGVhcmxlc3NHYXRlQnVmSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8izwMKHUNvbmZpZ0RhdGFUZWFybGVzc0dhdGVCdWZJ\n            bmZvEgoKAklEGAIgASgFEj8KCEZ1bmNUeXBlGAMgASgOMi0uQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuVGVhcmxlc3NHYXRlQnVmRnVuY1R5cGUSFQoNQWN0aXZl\n            Q29uZElkcxgEIAMoBRI+CglTdGFnZVR5cGUYBSABKA4yKy5CbGFja0phY2su\n            Q29uZmlnRGF0YS5UZWFybGVzc0dhdGVTdGFnZVR5cGUSCgoCUDEYBiABKAUS\n            CgoCUDIYByABKAUSCgoCUDMYCCABKAUSCgoCUDQYCSABKAUSCgoCUDUYCiAB\n            KAUSQAoOUHJvcGVydGllc0xpc3QYCyADKAsyKC5CbGFja0phY2suQ29uZmln\n            RGF0YS5Db21tb25Qcm9wZXJ0eUluZm8SGgoSUmVtb3ZlQWZ0ZXJUcmlnZ2Vy\n            GAwgASgIEgwKBEljb24YDSABKAkSDgoGSWNvbkJnGA4gASgJEhAKCEJ1ZlNw\n            aW5lGA8gASgJEhgKEEJ1ZlNwaW5lUHJvcGVydHkYECABKAUSEgoKRGVzY1N0\n            cktleRgRIAEoCRISCgpOYW1lU3RyS2V5GBIgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateBufInfo), ConfigDataTearlessGateBufInfo.Parser, new string[17]
			{
				"ID", "FuncType", "ActiveCondIds", "StageType", "P1", "P2", "P3", "P4", "P5", "PropertiesList",
				"RemoveAfterTrigger", "Icon", "IconBg", "BufSpine", "BufSpineProperty", "DescStrKey", "NameStrKey"
			}, null, null, null)
		}));
	}
}
