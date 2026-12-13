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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjBDb25maWdEYXRhVGFpV3VYaVNodWFpVHJ1ZUNvbG9yQ3JpY2tldEluZm8u\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrsCCipDb25maWdEYXRhVGFp\n            V3VYaVNodWFpVHJ1ZUNvbG9yQ3JpY2tldEluZm8SCgoCSUQYAiABKAUSDwoH\n            R3JvdXBJRBgDIAEoBRJFCglDb2xvclR5cGUYBCABKA4yMi5CbGFja0phY2su\n            Q29uZmlnRGF0YS5UYWlXdVhpU2h1YWlDcmlja2V0Q29sb3JUeXBlEg0KBUdy\n            YWRlGAUgASgFEhEKCVNlbGxQcmljZRgGIAEoBRIYChBDcmlja2V0THVja0Rl\n            bHRhGAcgASgFEhIKCkJhdHRsZVByb3AYCCABKAUSDwoHSXNUcmFzaBgJIAEo\n            CBITCgtDcmlja2V0SWNvbhgKIAEoCRIbChNUcnVlQ29sb3JOYW1lU3RyS2V5\n            GAsgASgJEhYKDlBvZW1UZXh0U3RyS2V5GAwgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
