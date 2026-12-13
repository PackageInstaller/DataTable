using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhSXRlbUluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvItIEChJDb25maWdEYXRhSXRlbUluZm8SCgoCSUQYAiABKAUSEgoKVmVy\r\n            c2lvblRhZxgDIAEoBRIsCgZSYXJpdHkYBCABKA4yHC5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5SYXJpdHkSMAoISXRlbVR5cGUYBSABKA4yHi5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5JdGVtVHlwZRIRCglEcm9wR3JvdXAYBiADKAUSEQoJU3Rh\r\n            Y2thYmxlGAcgASgIEhAKCFN0YWNrTnVtGAggASgFEhEKCURpcmVjdFVzZRgJ\r\n            IAEoCBI5CgxVc2VDb25kaXRpb24YCiADKAsyIy5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Db25kaXRpb25JbmZvEjIKB0Z1blR5cGUYCyABKA4yIS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtRnVuVHlwZRIRCglGdW5QYXJhbXMYDCADKAUS\r\n            DgoGSGlkZGVuGA0gASgIEjYKC0dldFBhdGhMaXN0GA4gAygLMiEuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuR2V0UGF0aERhdGESEAoISXRlbUljb24YDyABKAkS\r\n            DgoGUUFUZXN0GBAgASgFEhMKC0JhZ01heENvdW50GBEgASgFEhYKDlNwZWNp\r\n            YWxUYWdJY29uGBIgASgJEhcKD1Jld2FyZFNvcnRJbmRleBgTIAEoBRIPCgdC\r\n            b3hJbmZvGBQgASgFEhYKDkl0ZW1OYW1lU3RyS2V5GBUgASgJEhYKDkl0ZW1E\r\n            ZXNjU3RyS2V5GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataItemInfo), ConfigDataItemInfo.Parser, new string[21]
			{
				"ID", "VersionTag", "Rarity", "ItemType", "DropGroup", "Stackable", "StackNum", "DirectUse", "UseCondition", "FunType",
				"FunParams", "Hidden", "GetPathList", "ItemIcon", "QATest", "BagMaxCount", "SpecialTagIcon", "RewardSortIndex", "BoxInfo", "ItemNameStrKey",
				"ItemDescStrKey"
			}, null, null, null)
		}));
	}
}
