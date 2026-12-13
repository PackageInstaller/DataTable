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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhVUxSQm94T3RoZXJJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKhAwoZQ29uZmlnRGF0YVVMUkJveE90aGVySW5mbxIKCgJJ\n            RBgCIAEoBRIQCghCb3hBc3NldBgDIAEoCRIXCg9TZXRPZlNldHVwQXNzZXQY\n            BCABKAkSFgoOSGFuZ1BhaW50QXNzZXQYBSABKAkSFAoMVUxSQ2xheUFzc2V0\n            GAYgASgJEhUKDUhlcm9DYXJkQXNzZXQYByABKAkSDwoHQ2RBc3NldBgIIAEo\n            CRIUCgxVTFJCYWRnZUFzZXQYCSABKAkSFwoPVW5sb2NrSGVhZEZyYW1lGAog\n            ASgFEhgKEEhlcm9EaXNwbGF5QXNzZXQYCyABKAkSFQoNRW50cnlCb3hBc3Nl\n            dBgMIAEoCRIVCg1UaW1lTGluZUFzc2V0GA0gASgJEhoKElN0YXJ0VGltZUxp\n            bmVBc3NldBgOIAEoCRIXCg9TZXRPZlNldHVwSW1hZ2UYDyABKAkSGgoSSGFu\n            Z1BhaW50SW1hZ2VMZWZ0GBAgASgJEhsKE0hhbmdQYWludEltYWdlUmlnaHQY\n            ESABKAkSEgoKTWluUmFvdGF0ZRgSIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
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
