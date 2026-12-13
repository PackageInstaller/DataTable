using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataULRBoxOtherInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataULRBoxOtherInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhVUxSQm94T3RoZXJJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKhAwoZQ29uZmlnRGF0YVVMUkJveE90aGVySW5mbxIKCgJJ\r\n            RBgCIAEoBRIQCghCb3hBc3NldBgDIAEoCRIXCg9TZXRPZlNldHVwQXNzZXQY\r\n            BCABKAkSFgoOSGFuZ1BhaW50QXNzZXQYBSABKAkSFAoMVUxSQ2xheUFzc2V0\r\n            GAYgASgJEhUKDUhlcm9DYXJkQXNzZXQYByABKAkSDwoHQ2RBc3NldBgIIAEo\r\n            CRIUCgxVTFJCYWRnZUFzZXQYCSABKAkSFwoPVW5sb2NrSGVhZEZyYW1lGAog\r\n            ASgFEhgKEEhlcm9EaXNwbGF5QXNzZXQYCyABKAkSFQoNRW50cnlCb3hBc3Nl\r\n            dBgMIAEoCRIVCg1UaW1lTGluZUFzc2V0GA0gASgJEhoKElN0YXJ0VGltZUxp\r\n            bmVBc3NldBgOIAEoCRIXCg9TZXRPZlNldHVwSW1hZ2UYDyABKAkSGgoSSGFu\r\n            Z1BhaW50SW1hZ2VMZWZ0GBAgASgJEhsKE0hhbmdQYWludEltYWdlUmlnaHQY\r\n            ESABKAkSEgoKTWluUmFvdGF0ZRgSIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRBoxOtherInfo), ConfigDataULRBoxOtherInfo.Parser, new string[17]
			{
				"ID", "BoxAsset", "SetOfSetupAsset", "HangPaintAsset", "ULRClayAsset", "HeroCardAsset", "CdAsset", "ULRBadgeAset", "UnlockHeadFrame", "HeroDisplayAsset",
				"EntryBoxAsset", "TimeLineAsset", "StartTimeLineAsset", "SetOfSetupImage", "HangPaintImageLeft", "HangPaintImageRight", "MinRaotate"
			}, null, null, null)
		}));
	}
}
