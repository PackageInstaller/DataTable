using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDelegateMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDelegateMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhRGVsZWdhdGVNaXNzaW9uSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ioAoKHUNvbmZpZ0RhdGFEZWxlZ2F0ZU1pc3Npb25J\r\n            bmZvEgoKAklEGAIgASgFEjQKCERpc3RyaWN0GAMgASgOMiIuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuRGlzdHJpY3RUeXBlEg4KBlNvcnRJRBgEIAEoBRIwCgRU\r\n            eXBlGAUgASgOMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRGVsZWdhdGVUeXBl\r\n            EhQKDElzRGlzcG9zYWJsZRgGIAEoCBI6CgdRdWFsaXR5GAcgASgOMikuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuRGVsZWdhdGVRdWFsaXR5VHlwZRISCgpJc0Fj\r\n            dGl2YXRlGAggASgFEkYKEFVubG9ja0NvbmRpdGlvbnMYCSADKAsyLC5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5EZWxlZ2F0ZVVubG9ja0NvbmRJbmZvEhwKFE9w\r\n            ZXJhdGlvbmFsQ29ubmVjdElEGAogASgFEj4KD01pc3Npb25TaG93VHlwZRgL\r\n            IAEoDjIlLkJsYWNrSmFjay5Db25maWdEYXRhLk1pc3Npb25TaG93VHlwZRIZ\r\n            ChFNaXNzaW9uU2hvd1BhcmFtMRgMIAEoBRIZChFNaXNzaW9uU2hvd1BhcmFt\r\n            MhgNIAEoBRISCgpEYWlseUxpbWl0GA4gASgFEhQKDENvbXBsZXRlVGltZRgP\r\n            IAEoBRI6ChRDaGFyYWN0ZXJSYXJpdHlMaW1pdBgQIAEoDjIcLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlJhcml0eRIbChNDaGFyYWN0ZXJDb3VudExpbWl0GBEg\r\n            ASgFEkQKDkFjY2VwdENvbmRMaXN0GBIgAygLMiwuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuRGVsZWdhdGVBY2NlcHRDb25kSW5mbxJECg5Bc3Npc3RDb25kTGlz\r\n            dBgTIAMoCzIsLkJsYWNrSmFjay5Db25maWdEYXRhLkRlbGVnYXRlQWNjZXB0\r\n            Q29uZEluZm8SFAoMQ2hhcmFjdGVyRXhwGBQgASgFEgwKBEdvbGQYFSABKAUS\r\n            EAoIUHJlc3RpZ2UYFiABKAUSEAoIRHJvcEljb24YFyABKAkSEQoJRmlyc3RE\r\n            cm9wGBggASgFEhUKDUNvbXBsZXRlZERyb3AYGSABKAUSGQoRQ2hhcmFjdGVy\r\n            RnJlZ21lbnQYGiABKAUSQAoKQm9udXNDb25kMRgbIAMoCzIsLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkRlbGVnYXRlQWNjZXB0Q29uZEluZm8SGAoQQm9udXNE\r\n            cm9wUmV3YXJkMRgcIAEoBRIfChdCb251c0NoYXJhY3RlckZyZWdtZW50MRgd\r\n            IAEoBRJACgpCb251c0NvbmQyGB4gAygLMiwuQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuRGVsZWdhdGVBY2NlcHRDb25kSW5mbxIYChBCb251c0Ryb3BSZXdhcmQy\r\n            GB8gASgFEh8KF0JvbnVzQ2hhcmFjdGVyRnJlZ21lbnQyGCAgASgFEkAKCkJv\r\n            bnVzQ29uZDMYISADKAsyLC5CbGFja0phY2suQ29uZmlnRGF0YS5EZWxlZ2F0\r\n            ZUFjY2VwdENvbmRJbmZvEhgKEEJvbnVzRHJvcFJld2FyZDMYIiABKAUSHwoX\r\n            Qm9udXNDaGFyYWN0ZXJGcmVnbWVudDMYIyABKAUSEgoKTmFtZVN0cktleRgk\r\n            IAEoCRISCgpEZXNjU3RyS2V5GCUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDelegateMissionInfo), ConfigDataDelegateMissionInfo.Parser, new string[36]
			{
				"ID", "District", "SortID", "Type", "IsDisposable", "Quality", "IsActivate", "UnlockConditions", "OperationalConnectID", "MissionShowType",
				"MissionShowParam1", "MissionShowParam2", "DailyLimit", "CompleteTime", "CharacterRarityLimit", "CharacterCountLimit", "AcceptCondList", "AssistCondList", "CharacterExp", "Gold",
				"Prestige", "DropIcon", "FirstDrop", "CompletedDrop", "CharacterFregment", "BonusCond1", "BonusDropReward1", "BonusCharacterFregment1", "BonusCond2", "BonusDropReward2",
				"BonusCharacterFregment2", "BonusCond3", "BonusDropReward3", "BonusCharacterFregment3", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
