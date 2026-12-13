using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAppointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAppointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhQXBwb2ludEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvIpcGChVDb25maWdEYXRhQXBwb2ludEluZm8SCgoCSUQYAiABKAUS\n            DQoFTGV2ZWwYAyABKAUSNgoLQXBwb2ludFR5cGUYBCABKA4yIS5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5BcHBvaW50VHlwZRI8CgxGdW5jdGlvblR5cGUYBSAB\n            KA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5HYW1lRnVuY3Rpb25UeXBlEhoK\n            ElJlbGF0ZWRMZXZlbElkTGlzdBgGIAMoBRI3CgpVbmxvY2tDb25kGAcgAygL\n            MiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIQCghJdGVt\n            SUNvbhgIIAEoCRIMCgRJY29uGAkgASgJEhIKCkVuZXJneUNvc3QYCiABKAUS\n            EQoJUGxheWVyRXhwGAsgASgFEhQKDE5vcm1hbERyb3BJZBgMIAEoBRIfChdO\n            b3JtYWxEYWlseVJld2FyZERyb3BJZBgNIAEoBRIZChFTcGVjaWFsRHJvcElk\n            TGlzdBgOIAMoBRIkChxTcGVjaWFsRGFpbHlSZXdhcmREcm9wSWRMaXN0GA8g\n            AygFEhMKC0RlZmF1bHRUaW1lGBAgASgFEhYKDkJhdHRsZVR1cm5UaW1lGBEg\n            ASgFEhEKCUNoYXJDb3VudBgSIAEoBRISCgpIZXJvUmFyaXR5GBMgAygFEhkK\n            EUZvcmJpZERhaWx5UmV3YXJkGBQgASgIEkQKDFByb3BlcnR5VHlwZRgVIAEo\n            DjIuLkJsYWNrSmFjay5Db25maWdEYXRhLkFwcG9pbnRBY3RvclByb3BlcnR5\n            VHlwZRIZChFOb3ZpY2VTcGVlZFJld2FyZBgWIAEoBRIZChFEZXNjcmlwdGlv\n            blN0cktleRgXIAEoCRISCgpOYW1lU3RyS2V5GBggASgJEhUKDUdvVE9TdHJT\n            dHJLZXkYGSABKAkSFAoMU291cmNlU3RyS2V5GBogASgJEhQKDFVubG9ja1N0\n            cktleRgbIAEoCRIXCg9SZXdhcmRUaXBTdHJLZXkYHCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAppointInfo), ConfigDataAppointInfo.Parser, new string[27]
			{
				"ID", "Level", "AppointType", "FunctionType", "RelatedLevelIdList", "UnlockCond", "ItemICon", "Icon", "EnergyCost", "PlayerExp",
				"NormalDropId", "NormalDailyRewardDropId", "SpecialDropIdList", "SpecialDailyRewardDropIdList", "DefaultTime", "BattleTurnTime", "CharCount", "HeroRarity", "ForbidDailyReward", "PropertyType",
				"NoviceSpeedReward", "DescriptionStrKey", "NameStrKey", "GoTOStrStrKey", "SourceStrKey", "UnlockStrKey", "RewardTipStrKey"
			}, null, null, null)
		}));
	}
}
