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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhQ2hhcmFjdGVyU2hvd0luZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvItcLChtDb25maWdEYXRhQ2hhcmFjdGVyU2hvd0luZm8S\n            CgoCSUQYAiABKAUSFQoNV29ybGRNYXBBbmdsZRgDIAEoBRIVCg1Xb3JsZE1h\n            cFNjbGFlGAQgASgFEhMKC093bmVyQ2hhcklkGAUgASgFEg4KBlNraW5JZBgG\n            IAEoBRIMCgRIZWFkGAcgASgJEhIKCkNpcmNsZUhlYWQYCCABKAkSDQoFU3Bp\n            bmUYCSABKAkSEAoIU3BpbmVOSFgYCiABKAkSFQoNU3BpbmVJbnZlcnRlZBgL\n            IAEoBRIRCglFeWVzSW1hZ2UYDCABKAkSFQoNTmFtZUltZ1ByZWZhYhgNIAEo\n            CRIPCgdSZXNQYXRoGA4gASgJEhkKEU1vdGlvblNldHRpbmdQYXRoGA8gASgJ\n            EhwKFFF1aWNrRmlnaHRBdHRrRWZmZWN0GBAgASgFEhYKDldlYXBvblNob3dU\n            eXBlGBEgASgFEiEKGVN0YXRpY1dlYXBvbk92ZXJyaWRlR3JhZGUYEiABKAUS\n            EQoJV2VhcG9uUmVzGBMgAygFEhQKDFRhcmdldFJhZGl1cxgUIAEoAhIWCg5N\n            b3ZlU3BlZWRSYXRpbxgVIAEoAhIQCghFZnhTY2FsZRgWIAEoAhI0CghCb2R5\n            VHlwZRgXIAEoDjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkNoYXJCb2R5VHlw\n            ZRI0CghGb290VHlwZRgYIAEoDjIiLkJsYWNrSmFjay5Db25maWdEYXRhLkNo\n            YXJGb290VHlwZRIbChNFeHRyYVRhcmdldERpc3RhbmNlGBkgASgFEhEKCVN0\n            b3J5SWRsZRgaIAEoCRIVCg1QZXJmZXJtYW5jZUlkGBsgASgFEhoKEkJyZWFr\n            UGVyZmVybWFuY2VJZBgcIAEoBRIbChNSZXN1bHRQZXJmZXJtYW5jZUlkGB0g\n            ASgFEhoKEkdhY2hhUGVyZmVybWFuY2VJZBgeIAEoBRIaChJWb2ljZVBlcmZl\n            cm1hbmNlSWQYHyABKAUSFAoMSGVyb1BhaW50aW5nGCAgASgJEhsKE1NlbGVj\n            dEFubm91bmNlVm9pY2UYISABKAkSGQoRRGVmYXVsdFNraWxsVm9pY2UYIiAB\n            KAkSSgoVU3BlY2lmeVNraWxsVm9pY2VMaXN0GCMgAygLMisuQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuU3BlY2lmeVNraWxsVm9pY2VJbmZvEhIKCkRvZGdlVm9p\n            Y2UYJCABKAkSGAoQQ2hhc2VBdHRhY2tWb2ljZRglIAEoCRIZChFEb3VibGVB\n            dHRhY2tWb2ljZRgmIAEoCRIXCg9GYXN0QXR0YWNrVm9pY2UYJyABKAkSHQoV\n            RGVmYXVsdEZvcm1hdGlvblZvaWNlGCggASgJElIKGVNwZWNpZnlGb3JtYXRp\n            b25Wb2ljZUxpc3QYKSADKAsyLy5CbGFja0phY2suQ29uZmlnRGF0YS5TcGVj\n            aWZ5Rm9ybWF0aW9uVm9pY2VJbmZvEhEKCURlYWRWb2ljZRgqIAEoCRIeChZE\n            aXZpbmVXZWFwb25FZmZlY3RMaXN0GCsgAygFEiAKGERpdmluZVdlYXBvbkVm\n            ZmVjdEVuYWJsZRgsIAEoCBIaChJXaXNoQ2FyZFNwaW5lU2NhbGUYLSABKAUS\n            GgoSV2lzaENhcmRTcGluZUJpYXNYGC4gASgCEhoKEldpc2hDYXJkU3BpbmVC\n            aWFzWRgvIAEoAhIkChxTa2lsbFByZWRpY3RHcmlkRWZmZWN0RnJpZW5kGDAg\n            ASgFEiMKG1NraWxsUHJlZGljdEdyaWRFZmZlY3RFbmVteRgxIAEoBRIPCgdW\n            aWRlb0lkGDIgASgFEhkKEUNoYXJhY3RlcklESW5Eb29yGDMgASgFEhoKEk5h\n            bWVQaW5nWWluZ1N0cktleRg0IAEoCRIUCgxDVk5hbWVTdHJLZXkYNSABKAkS\n            GAoQSGVyb1BvZXRyeVN0cktleRg2IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
