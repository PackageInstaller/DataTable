using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftChapterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftChapterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhUmlmdENoYXB0ZXJJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKwAwoZQ29uZmlnRGF0YVJpZnRDaGFwdGVySW5mbxIKCgJJ\n            RBgCIAEoBRI9ChBVbmxvY2tDb25kaXRpb25zGAMgAygLMiMuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIPCgdPcGVuR01UGAQgASgJEjgK\n            BEhhcmQYBSABKA4yKi5CbGFja0phY2suQ29uZmlnRGF0YS5SaWZ0Q2hhcHRl\n            ckRpZmZpY3VsdBIWCg5SZWxhdGVkQ2hhcHRlchgGIAEoBRIWCg5SaWZ0U2Vj\n            dGlvbklkcxgHIAMoBRIcChRSZXdhcmROZWVkU3RhckNvdW50cxgIIAMoBRIP\n            CgdSZXdhcmRzGAkgAygFEg0KBUltYWdlGAogASgJEhsKE0NoYXB0ZXJCR1By\n            ZWZhYk5hbWUYCyABKAkSHAoUQ2hhcHRlck1hcFByZWZhYk5hbWUYDCABKAkS\n            EAoISXNPcGVuZWQYDSABKAgSGgoSQ2hhcHRlckluZGV4U3RyS2V5GA4gASgJ\n            EhIKCk5hbWVTdHJLZXkYDyABKAkSEgoKRGVzY1N0cktleRgQIAEoCWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftChapterInfo), ConfigDataRiftChapterInfo.Parser, new string[15]
			{
				"ID", "UnlockConditions", "OpenGMT", "Hard", "RelatedChapter", "RiftSectionIds", "RewardNeedStarCounts", "Rewards", "Image", "ChapterBGPrefabName",
				"ChapterMapPrefabName", "IsOpened", "ChapterIndexStrKey", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
