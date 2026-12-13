using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorBufTargetFilterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorBufTargetFilterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhQWN0b3JCdWZUYXJnZXRGaWx0ZXJJbmZvLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byKrCwoiQ29uZmlnRGF0YUFjdG9yQnVmVGFy\n            Z2V0RmlsdGVySW5mbxIKCgJJRBgCIAEoBRIcChRDYXN0VGFyZ2V0RmlsdGVy\n            VHlwZRgDIAEoBRJRChhDYXN0VGFyZ2V0RmlsdGVyVHlwZUxpc3QYBCADKA4y\n            Ly5CbGFja0phY2suQ29uZmlnRGF0YS5CdWZUYXJnZXRGaWx0ZXJUYXJnZXRU\n            eXBlEiUKHUNhc3RUYXJnZXRGaWx0ZXJUeXBlUGFyYW1MaXN0GAUgAygFEhUK\n            DUlzSW5jbHVkZVNlbGYYBiABKAgSMQoGR2VuZGVyGAcgAygOMiEuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQWN0b3JHZW5kZXISMgoJQWN0b3JTaWduGAggAygO\n            Mh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEjAKBkV0aG5pYxgJ\n            IAMoDjIgLkJsYWNrSmFjay5Db25maWdEYXRhLkV0aG5pY1R5cGUSMAoGQ2Fy\n            ZWVyGAogAygOMiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2FyZWVyVHlwZRIw\n            CgZDbGlxdWUYCyADKA4yIC5CbGFja0phY2suQ29uZmlnRGF0YS5DbGlxdWVU\n            eXBlEhEKCUdyb3VuZEJ1ZhgMIAMoBRITCgtVbkdyb3VuZEJ1ZhgNIAMoBRIQ\n            CghNb3ZlVHlwZRgOIAEoBRIWCg5Db21wYXJlMlRhcmdldBgPIAMoBRIcChRD\n            b21wYXJlMlRhcmdldFBhcmFtcxgQIAMoBRIeChZDaGFyUHJvcENvbXBhcmUy\n            VGFyZ2V0GBEgAygFEhsKE0NvbnRhaW5zQnVmQ2F0ZWdvcnkYEiADKAUSHQoV\n            VW5Db250YWluc0J1ZkNhdGVnb3J5GBMgAygFEhQKDENvbnRhaW5CdWZJRBgU\n            IAEoBRIWCg5VbkNvbnRhaW5CdWZJRBgVIAEoBRIRCglIcFBlcmNlbnQYFiAD\n            KAUSEAoIU29ydFByb3AYFyABKAUSEQoJU29ydE9yZGVyGBggASgFEiUKHUNv\n            bnRhaW5CdWZJREFuZElzQXR0YWNoQnlTZWxmGBkgASgFEicKH1VuQ29udGFp\n            bkJ1ZklEQW5kSXNBdHRhY2hCeVNlbGYYGiABKAUSJwofSXNDaGVja1Rhcmdl\n            dEJlQXR0YWNrRGFtYWdlRmxhZxgbIAEoCBIkChxUYXJnZXRCZUF0dGFja0Rh\n            bWFnZUZsYWdDb25kGBwgASgFEiQKHFRhcmdldEJlQXR0YWNrRGFtYWdlU2tp\n            bGxTcmMYHSABKAUSHwoXU3VtTnVtYmVyT2ZTa2lsbE5vdEluQ0QYHiADKAUS\n            KgoiSW5DdXJyZW50Q29udGV4dFNraWxsQWZmZWN0VGFyZ2V0cxgfIAEoBRIZ\n            ChFJc0FjdGlvbkluaXRpYXRvchggIAEoBRIlCh1UYXJnZXRJc0NvdW50bGVz\n            c1RpZXNFbmRwb2ludBghIAEoBRI0CixJbkN1cnJlbnRDb250ZXh0U2tpbGxF\n            eHRyYUxvZ2ljQWZmZWN0VGFyZ2V0cxgiIAEoBRInCh9JbkN1cnJlbnRDb250\n            ZXh0U2tpbGxHcmlkU2VsZWN0GCMgASgFEhMKC0lzQWN0aW9uRW5kGCQgASgF\n            EioKIklzQmVoaW5kTWVXaGVuRGlyZWN0aW9uU2tpbGxBdHRhY2sYJSABKAUS\n            HAoUU3VtTnVtYmVyT2ZTa2lsbEluQ0QYJiADKAUSIgoaVGFyZ2V0SXNTcmNB\n            Y3Rvck9mVGhpc0J1ZmYYJyABKAUSHAoUU2V0QnVmU3JjQXNGaWx0ZXJTcmMY\n            KCABKAUSEgoKSWdub3JlRGVhZBgpIAEoCBIVCg1TaWduUmVzdHJhaW50GCog\n            ASgFEhwKFENvbnRhaW5CdWZJREFuZExldmVsGCsgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorBufTargetFilterInfo), ConfigDataActorBufTargetFilterInfo.Parser, new string[42]
			{
				"ID", "CastTargetFilterType", "CastTargetFilterTypeList", "CastTargetFilterTypeParamList", "IsIncludeSelf", "Gender", "ActorSign", "Ethnic", "Career", "Clique",
				"GroundBuf", "UnGroundBuf", "MoveType", "Compare2Target", "Compare2TargetParams", "CharPropCompare2Target", "ContainsBufCategory", "UnContainsBufCategory", "ContainBufID", "UnContainBufID",
				"HpPercent", "SortProp", "SortOrder", "ContainBufIDAndIsAttachBySelf", "UnContainBufIDAndIsAttachBySelf", "IsCheckTargetBeAttackDamageFlag", "TargetBeAttackDamageFlagCond", "TargetBeAttackDamageSkillSrc", "SumNumberOfSkillNotInCD", "InCurrentContextSkillAffectTargets",
				"IsActionInitiator", "TargetIsCountlessTiesEndpoint", "InCurrentContextSkillExtraLogicAffectTargets", "InCurrentContextSkillGridSelect", "IsActionEnd", "IsBehindMeWhenDirectionSkillAttack", "SumNumberOfSkillInCD", "TargetIsSrcActorOfThisBuff", "SetBufSrcAsFilterSrc", "IgnoreDead",
				"SignRestraint", "ContainBufIDAndLevel"
			}, null, null, null)
		}));
	}
}
