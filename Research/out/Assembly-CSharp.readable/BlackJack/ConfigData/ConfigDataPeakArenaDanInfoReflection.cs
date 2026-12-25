using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaDanInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaDanInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhUGVha0FyZW5hRGFuSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8itAgKGkNvbmZpZ0RhdGFQZWFrQXJlbmFEYW5JbmZvEgoK\r\n            AklEGAIgASgFEhIKCkRpc3BsYXlEYW4YAyABKAUSEAoIRGFuR3JvdXAYBCAB\r\n            KAUSFgoOSXNEYW5Qcm90ZWN0ZWQYBSABKAgSFQoNQmFzZWxpbmVTY29yZRgG\r\n            IAEoBRIUCgxCYXNlbGluZVN0YXIYByABKAUSFAoMV2luQmFzaWNTdGFyGAgg\r\n            ASgFEhUKDUxvc3NCYXNpY1N0YXIYCSABKAUSFQoNTmV4dFNlYXNvbkRhbhgK\r\n            IAEoBRJDChFXaW5TY29yZURpZmZCb251cxgLIAMoCzIoLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLlBlYWtBcmVuYVNjb3JlRGlmZhJEChJMb3NzU2NvcmVEaWZm\r\n            Qm9udXMYDCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5QZWFrQXJlbmFT\r\n            Y29yZURpZmYSUAoYQ29uc2VjdXRpdmVXaW5TY29yZUJvbnVzGA0gAygLMi4u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuUGVha0FyZW5hQ29uc2VjdXRpdmVXaW5z\r\n            EhUKDVdpbkJhc2ljU2NvcmUYDiABKAUSFgoOTG9zc0Jhc2ljU2NvcmUYDyAB\r\n            KAUSRAoVV2FpdGluZ1RpbWVBZGp1c3RtZW50GBAgAygLMiUuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuV2FpdGluZ1RpbWVJbmZvEh8KF0NvbnRpbnVlTWF0Y2hQ\r\n            cm90ZWN0aW9uGBEgASgFEnUKKUNvbnNlY3V0aXZlV2luc01hdGNobWFraW5n\r\n            U2NvcmVBZGp1c3RtZW50GBIgAygLMkIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            UGVha0FyZW5hQ29uc2VjdXRpdmVXaW5zTWF0Y2htYWtpbmdTY29yZUluZm8S\r\n            FQoNSG90QmFzaWNTY29yZRgTIAEoBRIaChJIb3RTY29yZUFkanVzdG1lbnQY\r\n            FCABKAUSFQoNSG90U2NvcmVSYW5nZRgVIAEoBRIYChBBY3Rpdml0eUhvdFNj\r\n            b3JlGBYgASgFEgwKBEljb24YFyABKAkSEgoKSWNvblByZWZhYhgYIAEoCRIf\r\n            ChdEYW5SZXdhcmRNYWlsVGVtcGxhdGVJZBgZIAEoBRIcChRGaXJzdERhblJl\r\n            d2FyZERyb3BJZBgaIAEoBRIaChJEYW5SZXdhcmRDb25kaXRpb24YGyABKAUS\r\n            FAoMSXNCYW5QaWNrTW9kGBwgASgIEhMKC0lzVGVhbUNoZWNrGB0gASgIEhkK\r\n            EUNhblVzZVByb3RlY3RJdGVtGB4gASgIEh8KF1VzZVB1YmxpY0JveFBsYXll\r\n            ckNvdW50GB8gASgFEhIKCk5hbWVTdHJLZXkYICABKAkSFQoNTWlub3JMdlN0\r\n            cktleRghIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaDanInfo), ConfigDataPeakArenaDanInfo.Parser, new string[32]
			{
				"ID", "DisplayDan", "DanGroup", "IsDanProtected", "BaselineScore", "BaselineStar", "WinBasicStar", "LossBasicStar", "NextSeasonDan", "WinScoreDiffBonus",
				"LossScoreDiffBonus", "ConsecutiveWinScoreBonus", "WinBasicScore", "LossBasicScore", "WaitingTimeAdjustment", "ContinueMatchProtection", "ConsecutiveWinsMatchmakingScoreAdjustment", "HotBasicScore", "HotScoreAdjustment", "HotScoreRange",
				"ActivityHotScore", "Icon", "IconPrefab", "DanRewardMailTemplateId", "FirstDanRewardDropId", "DanRewardCondition", "IsBanPickMod", "IsTeamCheck", "CanUseProtectItem", "UsePublicBoxPlayerCount",
				"NameStrKey", "MinorLvStrKey"
			}, null, null, null)
		}));
	}
}
