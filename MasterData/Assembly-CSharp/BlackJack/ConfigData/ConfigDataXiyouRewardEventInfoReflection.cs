using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouRewardEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouRewardEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhWGl5b3VSZXdhcmRFdmVudEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIm0KHkNvbmZpZ0RhdGFYaXlvdVJld2FyZEV2ZW50\n            SW5mbxIKCgJJRBgCIAEoBRIYChBSZXdhcmRJdGVtSWRMaXN0GAMgAygFEhEK\n            CUNhbkdldEFsbBgEIAEoCBISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouRewardEventInfo), ConfigDataXiyouRewardEventInfo.Parser, new string[4] { "ID", "RewardItemIdList", "CanGetAll", "DescStrKey" }, null, null, null)
		}));
	}
}
