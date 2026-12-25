using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHotSpringLevelMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHotSpringLevelMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhSG90U3ByaW5nTGV2ZWxNYXBJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLABAofQ29uZmlnRGF0YUhvdFNwcmluZ0xldmVs\r\n            TWFwSW5mbxIKCgJJRBgCIAEoBRIUCgxMZXZlbFNlY29uZHMYAyABKAUSFgoO\r\n            V2lzaFNwYXduU3BlZWQYBCABKAUSFgoOTWF4V2lzaGVzT25NYXAYBSABKAUS\r\n            QgoTV2lzaFNwYXduV2VpZ2h0TGlzdBgGIAMoCzIlLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLldpc2hTcGF3bldlaWdodBIZChFXaXNoQ29tcGxldGVTY29yZRgH\r\n            IAEoBRIYChBXaXNoQ291bnRPblN0YXJ0GAggASgFEh4KFldpc2hTcGF3bkNE\r\n            TWlsbFNlY29uZHMYCSABKAUSGwoTRW5hYmxlTGlrZWJpbGl0eUdldBgKIAEo\r\n            CBIoCiBMaWtlYmlsaXR5R2V0VmFsdWVPbldpc2hDb21wbGV0ZRgLIAEoBRIr\r\n            CiNMaWtlYmlsaXR5QnViYmxlRHVyYXRpb25NaWxsU2Vjb25kcxgMIAEoBRIT\r\n            CgtFbmFibGVDb21ibxgNIAEoCBIVCg1FbmFibGVTcGFUaW1lGA4gASgIEhUK\r\n            DUVuYWJsZVRlYVdpc2gYDyABKAgSMworTGlrZUJ1YmJsZVNwYXduUHJvYmFi\r\n            aWxpdHlQZXJTZWNvbmRQZXJBY3RvchgQIAEoBRIlCh1MaWtlQnViYmxlR3Vh\r\n            cmFudGVlZERyYXdDb3VudBgRIAEoBRIfChdNYXhUZWFXaXNoQ291bnRTYW1l\r\n            VGltZRgSIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHotSpringLevelMapInfo), ConfigDataHotSpringLevelMapInfo.Parser, new string[17]
			{
				"ID", "LevelSeconds", "WishSpawnSpeed", "MaxWishesOnMap", "WishSpawnWeightList", "WishCompleteScore", "WishCountOnStart", "WishSpawnCDMillSeconds", "EnableLikebilityGet", "LikebilityGetValueOnWishComplete",
				"LikebilityBubbleDurationMillSeconds", "EnableCombo", "EnableSpaTime", "EnableTeaWish", "LikeBubbleSpawnProbabilityPerSecondPerActor", "LikeBubbleGuaranteedDrawCount", "MaxTeaWishCountSameTime"
			}, null, null, null)
		}));
	}
}
