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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChhDb25maWdEYXRhSXRlbUluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\n            b3RvItIEChJDb25maWdEYXRhSXRlbUluZm8SCgoCSUQYAiABKAUSEgoKVmVy\n            c2lvblRhZxgDIAEoBRIsCgZSYXJpdHkYBCABKA4yHC5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5SYXJpdHkSMAoISXRlbVR5cGUYBSABKA4yHi5CbGFja0phY2su\n            Q29uZmlnRGF0YS5JdGVtVHlwZRIRCglEcm9wR3JvdXAYBiADKAUSEQoJU3Rh\n            Y2thYmxlGAcgASgIEhAKCFN0YWNrTnVtGAggASgFEhEKCURpcmVjdFVzZRgJ\n            IAEoCBI5CgxVc2VDb25kaXRpb24YCiADKAsyIy5CbGFja0phY2suQ29uZmln\n            RGF0YS5Db25kaXRpb25JbmZvEjIKB0Z1blR5cGUYCyABKA4yIS5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5JdGVtRnVuVHlwZRIRCglGdW5QYXJhbXMYDCADKAUS\n            DgoGSGlkZGVuGA0gASgIEjYKC0dldFBhdGhMaXN0GA4gAygLMiEuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuR2V0UGF0aERhdGESEAoISXRlbUljb24YDyABKAkS\n            DgoGUUFUZXN0GBAgASgFEhMKC0JhZ01heENvdW50GBEgASgFEhYKDlNwZWNp\n            YWxUYWdJY29uGBIgASgJEhcKD1Jld2FyZFNvcnRJbmRleBgTIAEoBRIPCgdC\n            b3hJbmZvGBQgASgFEhYKDkl0ZW1OYW1lU3RyS2V5GBUgASgJEhYKDkl0ZW1E\n            ZXNjU3RyS2V5GBYgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
