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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjJDb25maWdEYXRhVGFpV3VYaVNodWFpQ3JpY2tldE5vcm1hbENvbG9ySW5m\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i0QIKLENvbmZpZ0RhdGFU\n            YWlXdVhpU2h1YWlDcmlja2V0Tm9ybWFsQ29sb3JJbmZvEgoKAklEGAIgASgF\n            Eg8KB0dyb3VwSUQYAyABKAUSRQoJQ29sb3JUeXBlGAQgASgOMjIuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuVGFpV3VYaVNodWFpQ3JpY2tldENvbG9yVHlwZRIN\n            CgVHcmFkZRgFIAEoBRIRCglTZWxsUHJpY2UYBiABKAUSGAoQQ3JpY2tldEx1\n            Y2tEZWx0YRgHIAEoBRISCgpCYXR0bGVQcm9wGAggASgFEg8KB0lzVHJhc2gY\n            CSABKAgSFAoMRGlzcGxheUNvbG9yGAogASgJEhEKCU5hbWVPcmRlchgLIAEo\n            BRIXCg9Db2xvck5hbWVTdHJLZXkYDCABKAkSGgoSTmFtZUF0U2Vjb25kU3Ry\n            S2V5GA0gASgJYgZwcm90bzM="), new FileDescriptor[2]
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
