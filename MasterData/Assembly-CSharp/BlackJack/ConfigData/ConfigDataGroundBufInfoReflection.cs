using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGroundBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGroundBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhR3JvdW5kQnVmSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i0gMKF0NvbmZpZ0RhdGFHcm91bmRCdWZJbmZvEgoKAklEGAIg\r\n            ASgFEjwKDVRyaWdnZXJGdW5jVHAYAyABKA4yJS5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5UcmlnZ2VyRnVuY1R5cGUSEQoJVmFsaWRDYW1wGAQgAygFEhEKCVZh\r\n            bGlkU2lnbhgFIAMoBRITCgtWYWxpZFRhcmdldBgGIAEoBRIQCghQcmlvcml0\r\n            eRgHIAEoBRIQCghDYXRlZ29yeRgIIAEoBRISCgpFbGFwc2VUdXJuGAkgASgF\r\n            EhMKC0NoYXJhY3RlcklEGAogASgFEg0KBVNpemVYGAsgASgFEg0KBVNpemVZ\r\n            GAwgASgFEhYKDlZhbGlkR3JpZFR5cGVzGA0gAygFEhAKCEJ1ZmZMaXN0GA4g\r\n            AygFEhQKDEFJTW92ZVdlaWdodBgPIAEoBRIaChJDYW5EZWxldGVCeUJ1ZkNh\r\n            bXAYECABKAUSOwoKQ2F0ZWdvcmllcxgRIAMoDjInLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkdyb3VuZEJ1ZkNhdGVnb3J5EhYKDk5hbWVEZXNjU3RyS2V5GBIg\r\n            ASgJEhYKDkJ1ZmZEZXNjU3RyS2V5GBMgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGroundBufInfo), ConfigDataGroundBufInfo.Parser, new string[18]
			{
				"ID", "TriggerFuncTp", "ValidCamp", "ValidSign", "ValidTarget", "Priority", "Category", "ElapseTurn", "CharacterID", "SizeX",
				"SizeY", "ValidGridTypes", "BuffList", "AIMoveWeight", "CanDeleteByBufCamp", "Categories", "NameDescStrKey", "BuffDescStrKey"
			}, null, null, null)
		}));
	}
}
