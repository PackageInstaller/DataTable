using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPassiveSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPassiveSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhUGFzc2l2ZVNraWxsSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8izAIKGkNvbmZpZ0RhdGFQYXNzaXZlU2tpbGxJbmZvEgoK\r\n            AklEGAIgASgFEhIKClZlcnNpb25UYWcYAyABKAUSEQoJQW5nZXJTbG90GAQg\r\n            ASgFEhEKCVNraWxsU3dhcBgFIAEoBRJACg5Qcm9wZXJ0aWVzTGlzdBgGIAMo\r\n            CzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxIO\r\n            CgZCdWZJZHMYByADKAUSFwoPU2tpbGxQb2ludHNDb3N0GAggASgFEhMKC0Jh\r\n            dHRsZVBvd2VyGAkgASgFEhUKDUlzRGlzcGxheU9uVUkYCiABKAgSDAoESWNv\r\n            bhgLIAEoCRISCgpOYW1lU3RyS2V5GAwgASgJEhIKCkRlc2NTdHJLZXkYDSAB\r\n            KAkSGwoTU2tpbGxUeXBlRGVzY1N0cktleRgOIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPassiveSkillInfo), ConfigDataPassiveSkillInfo.Parser, new string[13]
			{
				"ID", "VersionTag", "AngerSlot", "SkillSwap", "PropertiesList", "BufIds", "SkillPointsCost", "BattlePower", "IsDisplayOnUI", "Icon",
				"NameStrKey", "DescStrKey", "SkillTypeDescStrKey"
			}, null, null, null)
		}));
	}
}
