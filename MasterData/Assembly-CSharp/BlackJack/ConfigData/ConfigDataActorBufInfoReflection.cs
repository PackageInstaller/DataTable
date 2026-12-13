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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhQWN0b3JCdWZJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byKODwoWQ29uZmlnRGF0YUFjdG9yQnVmSW5mbxIKCgJJRBgCIAEo\n            BRISCgpJc0NoaWxkQnVmGAMgASgIEhAKCExpZmVUaW1lGAQgASgFEjMKCEZ1\n            bmNUeXBlGAUgASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQnVmRnVuY1R5\n            cGUSEgoKRnVuY1BhcmFtcxgGIAMoBRJEChVBY3RpdmVCYXR0bGVTdGFnZVR5\n            cGUYByABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVTdGFnZVR5\n            cGUSFQoNQWN0aXZlQ29uZElkcxgIIAMoBRJACg5Qcm9wZXJ0aWVzTGlzdBgJ\n            IAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5m\n            bxI+ChBfRmlnaHRMb2dpY0ZsYWdzGAogAygOMiQuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuRmlnaHRMb2dpY0ZsYWcSHAoURmlnaHRMb2dpY0ZsYWdQYXJhbXMY\n            CyADKAUSGAoQQXR0YWNoQ2hpbGRCdWZmcxgMIAMoBRISCgpJZ25vcmVEZWFk\n            GA0gASgIEhMKC0dyb3VuZEJ1ZklEGA4gASgFEh0KFUdyb3VuZEJ1ZkdlbmVy\n            YXRlUnVsZRgPIAEoCBI2CgtSZXBsYWNlUnVsZRgQIAEoDjIhLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLlJlcGxhY2VSdWxlEg8KB1N1YlR5cGUYESABKAUSEAoI\n            UHJpb3JpdHkYEiABKAUSFgoOTmV4dFJhbmtCdWZmSWQYEyABKAUSEgoKT3Zl\n            cmxhcE1heBgUIAEoBRIQCghMZXZlbE1heBgVIAEoBRIcChRMZXZlbFByb3Bl\n            cnRpZXNNdWx0aRgWIAEoBRI1CgpDYXRlZ29yaWVzGBcgAygOMiEuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQnVmQ2F0ZWdvcnkSFQoNT3RoZXJCdWZmRmxhZxgY\n            IAEoCBIWCg5DYW5CZURpc3BlcnNlZBgZIAEoCBIQCghDYW5TdGVhbBgaIAEo\n            CBIRCglDYW5TcHJlYWQYGyABKAgSIQoZQ2FuQmVEaXNhYmxlQnlOb1NlbnNh\n            dGlvbhgcIAEoCBIcChRDYW5CZVByZXZlbnREaXNwZXJzZRgdIAEoCBI7CgxE\n            ZXRhY2hQZXJpb2QYHiABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5CdWZE\n            ZXRhY2hQZXJpb2QSPgoMRGV0YWNoQWN0aW9uGB8gASgOMiguQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEuQnVmTGlmZVJlYWNoQWN0aW9uEhkKEURldGFjaEFjdGlv\n            blBhcmFtGCAgAygFEkEKD0FsbERldGFjaEFjdGlvbhghIAEoDjIoLkJsYWNr\n            SmFjay5Db25maWdEYXRhLkJ1ZkxpZmVSZWFjaEFjdGlvbhIcChRBbGxEZXRh\n            Y2hBY3Rpb25QYXJhbRgiIAMoBRIQCghUcmlnZXJDRBgjIAEoBRIUCgxUcmln\n            Z2VyVGltZXMYJCABKAUSHwoXVHJpZ2dlclRpbWVzTWF4RWFjaFR1cm4YJSAB\n            KAUSIQoZVHJpZ2dlclRpbWVzTWF4RWFjaEFjdGlvbhgmIAEoBRIXCg9Ucmln\n            Z2VyTmV4dFR1cm4YJyABKAgSEQoJQWRkRWZmZWN0GCggASgFEhIKCkxvb3BF\n            ZmZlY3QYKSABKAUSFAoMUmVtb3ZlRWZmZWN0GCogASgFEhMKC0NoYWluRWZm\n            ZWN0GCsgASgFEhsKE0xldmVsTG9vcEVmZmVjdExpc3QYLCADKAUSEAoIQWRk\n            U291bmQYLSABKAkSEwoLUmVtb3ZlU291bmQYLiABKAkSGwoTRGlzcGxheUVm\n            ZmVjdEluU2hvdxgvIAEoCBIZChFUcmlnZ2VyQmVoYXZpb3JJZBgwIAEoBRJG\n            ChNUcmlnZ2VyQmVoYXZpb3JUeXBlGDEgASgOMikuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuVHJpZ2dlckJlaGF2aW9yVHlwZRIVCg1Ta2lsbFBpcGVsaW5lGDIg\n            ASgIEjMKB1Zpc2libGUYMyABKA4yIi5CbGFja0phY2suQ29uZmlnRGF0YS5C\n            dWZmU2hvd1R5cGUSRAoSSWNvbkJhY2tncm91bmRUeXBlGDQgASgOMiguQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSWNvbkJhY2tncm91bmRUeXBlEgwKBEljb24Y\n            NSABKAkSNwovQ2FuRGV0YWNoQnlJbm5lclNraWxsSGVhbE9yRGFtYWdlQnlU\n            cmlnZ2VyVGltZXMYNiABKAgSGAoQSXNCYXRjaEF0dGFjaEJ1Zhg3IAEoBRJB\n            ChZJZ25vcmVUYXJnZXRDYXRlZ29yaWVzGDggAygOMiEuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuQnVmQ2F0ZWdvcnkSFgoOTmFtZURlc2NTdHJLZXkYOSABKAkS\n            FgoOQnVmZkRlc2NTdHJLZXkYOiABKAkSHQoVQnVmZkR5bmFtaWNEZXNjU3Ry\n            S2V5GDsgASgJYgZwcm90bzM="), new FileDescriptor[2]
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
