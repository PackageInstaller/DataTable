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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhV2VhcG9uR3JhZGVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byK3BQoZQ29uZmlnRGF0YVdlYXBvbkdyYWRlSW5mbxIKCgJJ\r\n            RBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEiwKBlJhcml0eRgEIAEoDjIc\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIMCgROZXh0GAUgASgFEhQK\r\n            DE5lZWRSZWNpcGVJZBgGIAEoBRIxCglOZWVkSXRlbXMYByADKAsyHi5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIVCg1OZWVkQ2hhckxldmVsGAgg\r\n            ASgFEjwKClBvcnBlcnRpZXMYCSADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5Db21tb25Qcm9wZXJ0eUluZm8SEwoLQWN0b3JCdWZmSWQYCiABKAUSFAoM\r\n            QWN0b3JCdWZmSWQxGAsgASgFEhQKDEFjdG9yQnVmZklkMhgMIAEoBRIUCgxB\r\n            Y3RvckJ1ZmZJZDMYDSABKAUSFgoOUmVwbGFjZVNraWxsSWQYDiABKAUSFwoP\r\n            UmVwbGFjZUlzQWN0aXZlGA8gASgIEhgKEEJlUmVwbGFjZVNraWxsSWQYECAB\r\n            KAUSGQoRQmVSZXBsYWNlSXNBY3RpdmUYESABKAgSEwoLQmF0dGxlUG93ZXIY\r\n            EiABKAUSFgoOV2VhcG9uUmVzSW5kZXgYEyABKAUSDgoGRWZmZWN0GBQgASgJ\r\n            EgwKBEljb24YFSABKAkSDQoFSW1hZ2UYFiABKAkSEgoKTmFtZVN0cktleRgX\r\n            IAEoCRISCgpEZXNjU3RyS2V5GBggASgJEhgKEEJ1ZmZJZDFEZXNTdHJLZXkY\r\n            GSABKAkSGAoQQnVmZklkMkRlc1N0cktleRgaIAEoCRIYChBCdWZmSWQzRGVz\r\n            U3RyS2V5GBsgASgJEhMKC1N0b3J5U3RyS2V5GBwgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
