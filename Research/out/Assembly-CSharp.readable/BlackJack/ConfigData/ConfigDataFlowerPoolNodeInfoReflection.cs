using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFlowerPoolNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFlowerPoolNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhRmxvd2VyUG9vbE5vZGVJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLvAgocQ29uZmlnRGF0YUZsb3dlclBvb2xOb2RlSW5m\r\n            bxIKCgJJRBgCIAEoBRIXCg9GbG93ZXJQb29sTGV2ZWwYAyABKAUSDAoESWNv\r\n            bhgEIAEoCRIwCghOb2RlRnVuYxgFIAMoCzIeLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLk5vZGVJbmZvEjYKDk5vZGVVbmxvY2tDb25kGAYgAygLMh4uQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQ29uZEluZm8SMQoJTWF0ZXJpYWxzGAcgAygLMh4u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEAoITmVlZFRpbWUYCCAB\r\n            KAUSEAoITm9kZU5hbWUYCSABKAkSEQoJTGluZU5hbWVzGAogASgJEhIKCk5h\r\n            bWVTdHJLZXkYCyABKAkSEgoKRGVzY1N0cktleRgMIAEoCRIgChhOb2RlVW5s\r\n            b2NrQ29uZERlc2NTdHJLZXkYDSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFlowerPoolNodeInfo), ConfigDataFlowerPoolNodeInfo.Parser, new string[12]
			{
				"ID", "FlowerPoolLevel", "Icon", "NodeFunc", "NodeUnlockCond", "Materials", "NeedTime", "NodeName", "LineNames", "NameStrKey",
				"DescStrKey", "NodeUnlockCondDescStrKey"
			}, null, null, null)
		}));
	}
}
