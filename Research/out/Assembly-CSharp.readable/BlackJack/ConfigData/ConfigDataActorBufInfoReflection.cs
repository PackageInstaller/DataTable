using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhQWN0b3JCdWZJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byKODwoWQ29uZmlnRGF0YUFjdG9yQnVmSW5mbxIKCgJJRBgCIAEo\r\n            BRISCgpJc0NoaWxkQnVmGAMgASgIEhAKCExpZmVUaW1lGAQgASgFEjMKCEZ1\r\n            bmNUeXBlGAUgASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQnVmRnVuY1R5\r\n            cGUSEgoKRnVuY1BhcmFtcxgGIAMoBRJEChVBY3RpdmVCYXR0bGVTdGFnZVR5\r\n            cGUYByABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVTdGFnZVR5\r\n            cGUSFQoNQWN0aXZlQ29uZElkcxgIIAMoBRJACg5Qcm9wZXJ0aWVzTGlzdBgJ\r\n            IAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5m\r\n            bxI+ChBfRmlnaHRMb2dpY0ZsYWdzGAogAygOMiQuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuRmlnaHRMb2dpY0ZsYWcSHAoURmlnaHRMb2dpY0ZsYWdQYXJhbXMY\r\n            CyADKAUSGAoQQXR0YWNoQ2hpbGRCdWZmcxgMIAMoBRISCgpJZ25vcmVEZWFk\r\n            GA0gASgIEhMKC0dyb3VuZEJ1ZklEGA4gASgFEh0KFUdyb3VuZEJ1ZkdlbmVy\r\n            YXRlUnVsZRgPIAEoCBI2CgtSZXBsYWNlUnVsZRgQIAEoDjIhLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlJlcGxhY2VSdWxlEg8KB1N1YlR5cGUYESABKAUSEAoI\r\n            UHJpb3JpdHkYEiABKAUSFgoOTmV4dFJhbmtCdWZmSWQYEyABKAUSEgoKT3Zl\r\n            cmxhcE1heBgUIAEoBRIQCghMZXZlbE1heBgVIAEoBRIcChRMZXZlbFByb3Bl\r\n            cnRpZXNNdWx0aRgWIAEoBRI1CgpDYXRlZ29yaWVzGBcgAygOMiEuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQnVmQ2F0ZWdvcnkSFQoNT3RoZXJCdWZmRmxhZxgY\r\n            IAEoCBIWCg5DYW5CZURpc3BlcnNlZBgZIAEoCBIQCghDYW5TdGVhbBgaIAEo\r\n            CBIRCglDYW5TcHJlYWQYGyABKAgSIQoZQ2FuQmVEaXNhYmxlQnlOb1NlbnNh\r\n            dGlvbhgcIAEoCBIcChRDYW5CZVByZXZlbnREaXNwZXJzZRgdIAEoCBI7CgxE\r\n            ZXRhY2hQZXJpb2QYHiABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5CdWZE\r\n            ZXRhY2hQZXJpb2QSPgoMRGV0YWNoQWN0aW9uGB8gASgOMiguQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQnVmTGlmZVJlYWNoQWN0aW9uEhkKEURldGFjaEFjdGlv\r\n            blBhcmFtGCAgAygFEkEKD0FsbERldGFjaEFjdGlvbhghIAEoDjIoLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkJ1ZkxpZmVSZWFjaEFjdGlvbhIcChRBbGxEZXRh\r\n            Y2hBY3Rpb25QYXJhbRgiIAMoBRIQCghUcmlnZXJDRBgjIAEoBRIUCgxUcmln\r\n            Z2VyVGltZXMYJCABKAUSHwoXVHJpZ2dlclRpbWVzTWF4RWFjaFR1cm4YJSAB\r\n            KAUSIQoZVHJpZ2dlclRpbWVzTWF4RWFjaEFjdGlvbhgmIAEoBRIXCg9Ucmln\r\n            Z2VyTmV4dFR1cm4YJyABKAgSEQoJQWRkRWZmZWN0GCggASgFEhIKCkxvb3BF\r\n            ZmZlY3QYKSABKAUSFAoMUmVtb3ZlRWZmZWN0GCogASgFEhMKC0NoYWluRWZm\r\n            ZWN0GCsgASgFEhsKE0xldmVsTG9vcEVmZmVjdExpc3QYLCADKAUSEAoIQWRk\r\n            U291bmQYLSABKAkSEwoLUmVtb3ZlU291bmQYLiABKAkSGwoTRGlzcGxheUVm\r\n            ZmVjdEluU2hvdxgvIAEoCBIZChFUcmlnZ2VyQmVoYXZpb3JJZBgwIAEoBRJG\r\n            ChNUcmlnZ2VyQmVoYXZpb3JUeXBlGDEgASgOMikuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuVHJpZ2dlckJlaGF2aW9yVHlwZRIVCg1Ta2lsbFBpcGVsaW5lGDIg\r\n            ASgIEjMKB1Zpc2libGUYMyABKA4yIi5CbGFja0phY2suQ29uZmlnRGF0YS5C\r\n            dWZmU2hvd1R5cGUSRAoSSWNvbkJhY2tncm91bmRUeXBlGDQgASgOMiguQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSWNvbkJhY2tncm91bmRUeXBlEgwKBEljb24Y\r\n            NSABKAkSNwovQ2FuRGV0YWNoQnlJbm5lclNraWxsSGVhbE9yRGFtYWdlQnlU\r\n            cmlnZ2VyVGltZXMYNiABKAgSGAoQSXNCYXRjaEF0dGFjaEJ1Zhg3IAEoBRJB\r\n            ChZJZ25vcmVUYXJnZXRDYXRlZ29yaWVzGDggAygOMiEuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuQnVmQ2F0ZWdvcnkSFgoOTmFtZURlc2NTdHJLZXkYOSABKAkS\r\n            FgoOQnVmZkRlc2NTdHJLZXkYOiABKAkSHQoVQnVmZkR5bmFtaWNEZXNjU3Ry\r\n            S2V5GDsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorBufInfo), ConfigDataActorBufInfo.Parser, new string[58]
			{
				"ID", "IsChildBuf", "LifeTime", "FuncType", "FuncParams", "ActiveBattleStageType", "ActiveCondIds", "PropertiesList", "_FightLogicFlags", "FightLogicFlagParams",
				"AttachChildBuffs", "IgnoreDead", "GroundBufID", "GroundBufGenerateRule", "ReplaceRule", "SubType", "Priority", "NextRankBuffId", "OverlapMax", "LevelMax",
				"LevelPropertiesMulti", "Categories", "OtherBuffFlag", "CanBeDispersed", "CanSteal", "CanSpread", "CanBeDisableByNoSensation", "CanBePreventDisperse", "DetachPeriod", "DetachAction",
				"DetachActionParam", "AllDetachAction", "AllDetachActionParam", "TrigerCD", "TriggerTimes", "TriggerTimesMaxEachTurn", "TriggerTimesMaxEachAction", "TriggerNextTurn", "AddEffect", "LoopEffect",
				"RemoveEffect", "ChainEffect", "LevelLoopEffectList", "AddSound", "RemoveSound", "DisplayEffectInShow", "TriggerBehaviorId", "TriggerBehaviorType", "SkillPipeline", "Visible",
				"IconBackgroundType", "Icon", "CanDetachByInnerSkillHealOrDamageByTriggerTimes", "IsBatchAttachBuf", "IgnoreTargetCategories", "NameDescStrKey", "BuffDescStrKey", "BuffDynamicDescStrKey"
			}, null, null, null)
		}));
	}
}
