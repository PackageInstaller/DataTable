using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhQ2hhcmFjdGVyU2hvd0luZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvItcLChtDb25maWdEYXRhQ2hhcmFjdGVyU2hvd0luZm8S\r\n            CgoCSUQYAiABKAUSFQoNV29ybGRNYXBBbmdsZRgDIAEoBRIVCg1Xb3JsZE1h\r\n            cFNjbGFlGAQgASgFEhMKC093bmVyQ2hhcklkGAUgASgFEg4KBlNraW5JZBgG\r\n            IAEoBRIMCgRIZWFkGAcgASgJEhIKCkNpcmNsZUhlYWQYCCABKAkSDQoFU3Bp\r\n            bmUYCSABKAkSEAoIU3BpbmVOSFgYCiABKAkSFQoNU3BpbmVJbnZlcnRlZBgL\r\n            IAEoBRIRCglFeWVzSW1hZ2UYDCABKAkSFQoNTmFtZUltZ1ByZWZhYhgNIAEo\r\n            CRIPCgdSZXNQYXRoGA4gASgJEhkKEU1vdGlvblNldHRpbmdQYXRoGA8gASgJ\r\n            EhwKFFF1aWNrRmlnaHRBdHRrRWZmZWN0GBAgASgFEhYKDldlYXBvblNob3dU\r\n            eXBlGBEgASgFEiEKGVN0YXRpY1dlYXBvbk92ZXJyaWRlR3JhZGUYEiABKAUS\r\n            EQoJV2VhcG9uUmVzGBMgAygFEhQKDFRhcmdldFJhZGl1cxgUIAEoAhIWCg5N\r\n            b3ZlU3BlZWRSYXRpbxgVIAEoAhIQCghFZnhTY2FsZRgWIAEoAhI0CghCb2R5\r\n            VHlwZRgXIAEoDjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkNoYXJCb2R5VHlw\r\n            ZRI0CghGb290VHlwZRgYIAEoDjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkNo\r\n            YXJGb290VHlwZRIbChNFeHRyYVRhcmdldERpc3RhbmNlGBkgASgFEhEKCVN0\r\n            b3J5SWRsZRgaIAEoCRIVCg1QZXJmZXJtYW5jZUlkGBsgASgFEhoKEkJyZWFr\r\n            UGVyZmVybWFuY2VJZBgcIAEoBRIbChNSZXN1bHRQZXJmZXJtYW5jZUlkGB0g\r\n            ASgFEhoKEkdhY2hhUGVyZmVybWFuY2VJZBgeIAEoBRIaChJWb2ljZVBlcmZl\r\n            cm1hbmNlSWQYHyABKAUSFAoMSGVyb1BhaW50aW5nGCAgASgJEhsKE1NlbGVj\r\n            dEFubm91bmNlVm9pY2UYISABKAkSGQoRRGVmYXVsdFNraWxsVm9pY2UYIiAB\r\n            KAkSSgoVU3BlY2lmeVNraWxsVm9pY2VMaXN0GCMgAygLMisuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuU3BlY2lmeVNraWxsVm9pY2VJbmZvEhIKCkRvZGdlVm9p\r\n            Y2UYJCABKAkSGAoQQ2hhc2VBdHRhY2tWb2ljZRglIAEoCRIZChFEb3VibGVB\r\n            dHRhY2tWb2ljZRgmIAEoCRIXCg9GYXN0QXR0YWNrVm9pY2UYJyABKAkSHQoV\r\n            RGVmYXVsdEZvcm1hdGlvblZvaWNlGCggASgJElIKGVNwZWNpZnlGb3JtYXRp\r\n            b25Wb2ljZUxpc3QYKSADKAsyLy5CbGFja0phY2suQ29uZmlnRGF0YS5TcGVj\r\n            aWZ5Rm9ybWF0aW9uVm9pY2VJbmZvEhEKCURlYWRWb2ljZRgqIAEoCRIeChZE\r\n            aXZpbmVXZWFwb25FZmZlY3RMaXN0GCsgAygFEiAKGERpdmluZVdlYXBvbkVm\r\n            ZmVjdEVuYWJsZRgsIAEoCBIaChJXaXNoQ2FyZFNwaW5lU2NhbGUYLSABKAUS\r\n            GgoSV2lzaENhcmRTcGluZUJpYXNYGC4gASgCEhoKEldpc2hDYXJkU3BpbmVC\r\n            aWFzWRgvIAEoAhIkChxTa2lsbFByZWRpY3RHcmlkRWZmZWN0RnJpZW5kGDAg\r\n            ASgFEiMKG1NraWxsUHJlZGljdEdyaWRFZmZlY3RFbmVteRgxIAEoBRIPCgdW\r\n            aWRlb0lkGDIgASgFEhkKEUNoYXJhY3RlcklESW5Eb29yGDMgASgFEhoKEk5h\r\n            bWVQaW5nWWluZ1N0cktleRg0IAEoCRIUCgxDVk5hbWVTdHJLZXkYNSABKAkS\r\n            GAoQSGVyb1BvZXRyeVN0cktleRg2IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterShowInfo), ConfigDataCharacterShowInfo.Parser, new string[53]
			{
				"ID", "WorldMapAngle", "WorldMapSclae", "OwnerCharId", "SkinId", "Head", "CircleHead", "Spine", "SpineNHX", "SpineInverted",
				"EyesImage", "NameImgPrefab", "ResPath", "MotionSettingPath", "QuickFightAttkEffect", "WeaponShowType", "StaticWeaponOverrideGrade", "WeaponRes", "TargetRadius", "MoveSpeedRatio",
				"EfxScale", "BodyType", "FootType", "ExtraTargetDistance", "StoryIdle", "PerfermanceId", "BreakPerfermanceId", "ResultPerfermanceId", "GachaPerfermanceId", "VoicePerfermanceId",
				"HeroPainting", "SelectAnnounceVoice", "DefaultSkillVoice", "SpecifySkillVoiceList", "DodgeVoice", "ChaseAttackVoice", "DoubleAttackVoice", "FastAttackVoice", "DefaultFormationVoice", "SpecifyFormationVoiceList",
				"DeadVoice", "DivineWeaponEffectList", "DivineWeaponEffectEnable", "WishCardSpineScale", "WishCardSpineBiasX", "WishCardSpineBiasY", "SkillPredictGridEffectFriend", "SkillPredictGridEffectEnemy", "VideoId", "CharacterIDInDoor",
				"NamePingYingStrKey", "CVNameStrKey", "HeroPoetryStrKey"
			}, null, null, null)
		}));
	}
}
