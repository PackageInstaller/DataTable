using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanAreaInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanAreaInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhWXVuU2hhbkFyZWFJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKmAgoZQ29uZmlnRGF0YVl1blNoYW5BcmVhSW5mbxIKCgJJ\n            RBgCIAEoBRIPCgdFbnRyeUlkGAMgASgFEjMKBFR5cGUYBCABKA4yJS5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5ZdW5TaGFuQXJlYVR5cGUSFQoNVW5sb2NrRXZl\n            bnRJZBgFIAEoBRIRCglEZWxheURheXMYBiABKAUSDgoGUmV3YXJkGAcgASgF\n            EhEKCVNjZW5lUGF0aBgIIAEoCRIUCgxDdXRJblZpZGVvSUQYCSABKAUSEgoK\n            T3V0VmlkZW9JRBgKIAEoBRITCgtMYXN0RXZlbnRJZBgLIAEoBRIXCg9CYWNr\n            Z3JvdW5kTXVzaWMYDCABKAkSEgoKTmFtZVN0cktleRgNIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanAreaInfo), ConfigDataYunShanAreaInfo.Parser, new string[12]
			{
				"ID", "EntryId", "Type", "UnlockEventId", "DelayDays", "Reward", "ScenePath", "CutInVideoID", "OutVideoID", "LastEventId",
				"BackgroundMusic", "NameStrKey"
			}, null, null, null)
		}));
	}
}
