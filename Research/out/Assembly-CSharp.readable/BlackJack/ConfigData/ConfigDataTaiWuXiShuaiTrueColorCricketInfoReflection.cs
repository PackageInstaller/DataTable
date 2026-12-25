using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiTrueColorCricketInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiTrueColorCricketInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhVGFpV3VYaVNodWFpVHJ1ZUNvbG9yQ3JpY2tldEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrsCCipDb25maWdEYXRhVGFp\r\n            V3VYaVNodWFpVHJ1ZUNvbG9yQ3JpY2tldEluZm8SCgoCSUQYAiABKAUSDwoH\r\n            R3JvdXBJRBgDIAEoBRJFCglDb2xvclR5cGUYBCABKA4yMi5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5UYWlXdVhpU2h1YWlDcmlja2V0Q29sb3JUeXBlEg0KBUdy\r\n            YWRlGAUgASgFEhEKCVNlbGxQcmljZRgGIAEoBRIYChBDcmlja2V0THVja0Rl\r\n            bHRhGAcgASgFEhIKCkJhdHRsZVByb3AYCCABKAUSDwoHSXNUcmFzaBgJIAEo\r\n            CBITCgtDcmlja2V0SWNvbhgKIAEoCRIbChNUcnVlQ29sb3JOYW1lU3RyS2V5\r\n            GAsgASgJEhYKDlBvZW1UZXh0U3RyS2V5GAwgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiTrueColorCricketInfo), ConfigDataTaiWuXiShuaiTrueColorCricketInfo.Parser, new string[11]
			{
				"ID", "GroupID", "ColorType", "Grade", "SellPrice", "CricketLuckDelta", "BattleProp", "IsTrash", "CricketIcon", "TrueColorNameStrKey",
				"PoemTextStrKey"
			}, null, null, null)
		}));
	}
}
