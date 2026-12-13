using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWeaponGradeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWeaponGradeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhV2VhcG9uR3JhZGVJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byK3BQoZQ29uZmlnRGF0YVdlYXBvbkdyYWRlSW5mbxIKCgJJ\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEiwKBlJhcml0eRgEIAEoDjIc\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIMCgROZXh0GAUgASgFEhQK\n            DE5lZWRSZWNpcGVJZBgGIAEoBRIxCglOZWVkSXRlbXMYByADKAsyHi5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIVCg1OZWVkQ2hhckxldmVsGAgg\n            ASgFEjwKClBvcnBlcnRpZXMYCSADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0\n            YS5Db21tb25Qcm9wZXJ0eUluZm8SEwoLQWN0b3JCdWZmSWQYCiABKAUSFAoM\n            QWN0b3JCdWZmSWQxGAsgASgFEhQKDEFjdG9yQnVmZklkMhgMIAEoBRIUCgxB\n            Y3RvckJ1ZmZJZDMYDSABKAUSFgoOUmVwbGFjZVNraWxsSWQYDiABKAUSFwoP\n            UmVwbGFjZUlzQWN0aXZlGA8gASgIEhgKEEJlUmVwbGFjZVNraWxsSWQYECAB\n            KAUSGQoRQmVSZXBsYWNlSXNBY3RpdmUYESABKAgSEwoLQmF0dGxlUG93ZXIY\n            EiABKAUSFgoOV2VhcG9uUmVzSW5kZXgYEyABKAUSDgoGRWZmZWN0GBQgASgJ\n            EgwKBEljb24YFSABKAkSDQoFSW1hZ2UYFiABKAkSEgoKTmFtZVN0cktleRgX\n            IAEoCRISCgpEZXNjU3RyS2V5GBggASgJEhgKEEJ1ZmZJZDFEZXNTdHJLZXkY\n            GSABKAkSGAoQQnVmZklkMkRlc1N0cktleRgaIAEoCRIYChBCdWZmSWQzRGVz\n            U3RyS2V5GBsgASgJEhMKC1N0b3J5U3RyS2V5GBwgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeaponGradeInfo), ConfigDataWeaponGradeInfo.Parser, new string[27]
			{
				"ID", "VersionTag", "Rarity", "Next", "NeedRecipeId", "NeedItems", "NeedCharLevel", "Porperties", "ActorBuffId", "ActorBuffId1",
				"ActorBuffId2", "ActorBuffId3", "ReplaceSkillId", "ReplaceIsActive", "BeReplaceSkillId", "BeReplaceIsActive", "BattlePower", "WeaponResIndex", "Effect", "Icon",
				"Image", "NameStrKey", "DescStrKey", "BuffId1DesStrKey", "BuffId2DesStrKey", "BuffId3DesStrKey", "StoryStrKey"
			}, null, null, null)
		}));
	}
}
