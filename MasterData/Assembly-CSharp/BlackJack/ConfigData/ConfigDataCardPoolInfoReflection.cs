using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhQ2FyZFBvb2xJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKIDQoWQ29uZmlnRGF0YUNhcmRQb29sSW5mbxIKCgJJRBgCIAEo\n            BRI0CghQb29sVHlwZRgDIAEoDjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkNh\n            cmRQb29sVHlwZRI4CgpQb29sVXBUeXBlGAQgASgOMiQuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuQ2FyZFBvb2xVcFR5cGUSFwoPU3BlY2lhbFRhZ1N0YXRlGAUg\n            ASgJEhAKCElzQ3VzdG9tGAYgASgIEhMKC0N1c3RvbUNvdW50GAcgASgFEhgK\n            EEN1c3RvbVJlc2V0VGltZXMYCCABKAUSHgoWQ3VzdG9tQ2FuZGlkYXRlQ2Fy\n            ZElkcxgJIAMoBRImCh5DdXN0b21TZWxlY3RDb3VudEZvckFjdGl2ZVBvb2wY\n            CiABKAUSGAoQQ3VzdG9tQWN0aXZlUG9vbBgLIAMoBRIcChRHdWFyYW50ZWVS\n            YXRlR3JvdXBJZBgMIAEoBRITCgtJc0d1YXJhbnRlZRgNIAEoCBIOCgZUaWNr\n            ZXQYDiABKAUSEwoLVGlja2V0UHJpY2UYDyABKAUSLQoGR3JvdXBzGBAgAygL\n            Mh0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW50UGFpchIOCgZTb3J0SWQYESAB\n            KAUSFAoMU3RhcnRUaW1lU3RyGBIgASgJEhIKCkVuZFRpbWVTdHIYEyABKAkS\n            FgoORGFpbHlGaXJzdEZyZWUYFCABKAgSHAoUU2luZ2xlU2VsZWN0VGltZXNN\n            YXgYFSABKAUSGQoRVGVuU2VsZWN0VGltZXNNYXgYFiABKAUSGAoQR3VhcmFu\n            dGVlR3JvdXBJRBgXIAEoBRIcChRDYXJkR3VhcmFudGVlVGltZXNJZBgYIAEo\n            BRIQCghBZHNJbWFnZRgZIAEoCRIQCghBZHNWaWRlbxgaIAEoCRITCgtIZXJv\n            UHJldmlldxgbIAMoBRI5ChFTZWxlY3RDYXJkUHJldmlldxgcIAMoCzIeLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEhIKCkFkc1ByZXZpZXcYHSAD\n            KAUSGAoQVG9nZ2xlQ2xpY2tJbWFnZRgeIAEoCRIaChJUb2dnbGVVbkNsaWNr\n            SW1hZ2UYHyABKAkSEQoJU3RhdGVEZXNjGCAgASgJEhgKEENob29zZVRpdGxl\n            U3RhdGUYISABKAkSFQoNV2lzaFBvb2xUaXRsZRgiIAEoCRIVCg1XaXNoUG9v\n            bEJHSW1nGCMgASgJEhQKDEJhbm5lclByZWZhYhgkIAEoCRIdChVXaXNoU2Vs\n            ZWN0UGFuZWxQcmVmYWIYJSABKAkSGQoRQmFubmVyVmlkZW9QcmVmYWIYJiAB\n            KAkSFwoPQmFubmVySW1hZ2VMZWZ0GCcgASgJEhgKEEJhbm5lckltYWdlUmln\n            aHQYKCABKAkSDgoGSXNPbmNlGCkgASgIEisKI1NlbGVjdE1heFN0YXJVcENo\n            YXJhY3RlckV4dHJhRHJvcElkGCogASgFEhUKDVByZXNlbnREcm9wSWQYKyAB\n            KAUSGwoTUHJlc2VudFNoYXJlR3JvdXBJZBgsIAEoBRIZChFVcEhlcm9FeHRy\n            YURyb3BJZBgtIAEoBRIaChJDb21IZXJvRXh0cmFEcm9wSWQYLiABKAUSPAoP\n            VW5Mb2NrQ29uZGl0aW9uGC8gAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            Q29uZGl0aW9uSW5mbxIQCghEdXJhdGlvbhgwIAEoBRI/Cg5TcGVjaWFsVGlj\n            a2V0cxgxIAMoCzInLkJsYWNrSmFjay5Db25maWdEYXRhLlNwZWNpYWxUaWNr\n            ZXRJbmZvEh8KF0Rpc2FibGVSZWNvbW1lbmRDb21iaW5lGDIgASgIEhgKEE5l\n            ZWRNYW51YWxVbmxvY2sYMyABKAgSEgoKQ29sbGVjdGlvbhg0IAEoBRIbChNU\n            ZVh1YW5GZW5nTGlHcm91cElkGDUgASgFEiAKGFRlWHVhbkZlbmdMaVRyaWdn\n            ZXJUaW1lcxg2IAEoBRIWCg5UZVh1YW5GZW5nTGlJZBg3IAEoBRISCgpOYW1l\n            U3RyS2V5GDggASgJEhgKEERldGFpbERlc2NTdHJLZXkYOSABKAkSIgoaQ2Fy\n            ZFBvb2xEZXNjRXh0cmFUaXBTdHJLZXkYOiABKAkSHwoXQ29sbGVjdGlvbkRl\n            c2NUSXBTdHJLZXkYOyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardPoolInfo), ConfigDataCardPoolInfo.Parser, new string[58]
			{
				"ID", "PoolType", "PoolUpType", "SpecialTagState", "IsCustom", "CustomCount", "CustomResetTimes", "CustomCandidateCardIds", "CustomSelectCountForActivePool", "CustomActivePool",
				"GuaranteeRateGroupId", "IsGuarantee", "Ticket", "TicketPrice", "Groups", "SortId", "StartTimeStr", "EndTimeStr", "DailyFirstFree", "SingleSelectTimesMax",
				"TenSelectTimesMax", "GuaranteeGroupID", "CardGuaranteeTimesId", "AdsImage", "AdsVideo", "HeroPreview", "SelectCardPreview", "AdsPreview", "ToggleClickImage", "ToggleUnClickImage",
				"StateDesc", "ChooseTitleState", "WishPoolTitle", "WishPoolBGImg", "BannerPrefab", "WishSelectPanelPrefab", "BannerVideoPrefab", "BannerImageLeft", "BannerImageRight", "IsOnce",
				"SelectMaxStarUpCharacterExtraDropId", "PresentDropId", "PresentShareGroupId", "UpHeroExtraDropId", "ComHeroExtraDropId", "UnLockCondition", "Duration", "SpecialTickets", "DisableRecommendCombine", "NeedManualUnlock",
				"Collection", "TeXuanFengLiGroupId", "TeXuanFengLiTriggerTimes", "TeXuanFengLiId", "NameStrKey", "DetailDescStrKey", "CardPoolDescExtraTipStrKey", "CollectionDescTIpStrKey"
			}, null, null, null)
		}));
	}
}
