using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiCricketNormalColorInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiCricketNormalColorInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhVGFpV3VYaVNodWFpQ3JpY2tldE5vcm1hbENvbG9ySW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i0QIKLENvbmZpZ0RhdGFU\r\n            YWlXdVhpU2h1YWlDcmlja2V0Tm9ybWFsQ29sb3JJbmZvEgoKAklEGAIgASgF\r\n            Eg8KB0dyb3VwSUQYAyABKAUSRQoJQ29sb3JUeXBlGAQgASgOMjIuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuVGFpV3VYaVNodWFpQ3JpY2tldENvbG9yVHlwZRIN\r\n            CgVHcmFkZRgFIAEoBRIRCglTZWxsUHJpY2UYBiABKAUSGAoQQ3JpY2tldEx1\r\n            Y2tEZWx0YRgHIAEoBRISCgpCYXR0bGVQcm9wGAggASgFEg8KB0lzVHJhc2gY\r\n            CSABKAgSFAoMRGlzcGxheUNvbG9yGAogASgJEhEKCU5hbWVPcmRlchgLIAEo\r\n            BRIXCg9Db2xvck5hbWVTdHJLZXkYDCABKAkSGgoSTmFtZUF0U2Vjb25kU3Ry\r\n            S2V5GA0gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiCricketNormalColorInfo), ConfigDataTaiWuXiShuaiCricketNormalColorInfo.Parser, new string[12]
			{
				"ID", "GroupID", "ColorType", "Grade", "SellPrice", "CricketLuckDelta", "BattleProp", "IsTrash", "DisplayColor", "NameOrder",
				"ColorNameStrKey", "NameAtSecondStrKey"
			}, null, null, null)
		}));
	}
}
