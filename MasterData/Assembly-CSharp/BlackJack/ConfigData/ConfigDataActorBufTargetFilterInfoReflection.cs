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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQWN0b3JCdWZUYXJnZXRGaWx0ZXJJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKrCwoiQ29uZmlnRGF0YUFjdG9yQnVmVGFy\r\n            Z2V0RmlsdGVySW5mbxIKCgJJRBgCIAEoBRIcChRDYXN0VGFyZ2V0RmlsdGVy\r\n            VHlwZRgDIAEoBRJRChhDYXN0VGFyZ2V0RmlsdGVyVHlwZUxpc3QYBCADKA4y\r\n            Ly5CbGFja0phY2suQ29uZmlnRGF0YS5CdWZUYXJnZXRGaWx0ZXJUYXJnZXRU\r\n            eXBlEiUKHUNhc3RUYXJnZXRGaWx0ZXJUeXBlUGFyYW1MaXN0GAUgAygFEhUK\r\n            DUlzSW5jbHVkZVNlbGYYBiABKAgSMQoGR2VuZGVyGAcgAygOMiEuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQWN0b3JHZW5kZXISMgoJQWN0b3JTaWduGAggAygO\r\n            Mh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0b3JTaWduEjAKBkV0aG5pYxgJ\r\n            IAMoDjIgLkJsYWNrSmFjay5Db25maWdEYXRhLkV0aG5pY1R5cGUSMAoGQ2Fy\r\n            ZWVyGAogAygOMiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2FyZWVyVHlwZRIw\r\n            CgZDbGlxdWUYCyADKA4yIC5CbGFja0phY2suQ29uZmlnRGF0YS5DbGlxdWVU\r\n            eXBlEhEKCUdyb3VuZEJ1ZhgMIAMoBRITCgtVbkdyb3VuZEJ1ZhgNIAMoBRIQ\r\n            CghNb3ZlVHlwZRgOIAEoBRIWCg5Db21wYXJlMlRhcmdldBgPIAMoBRIcChRD\r\n            b21wYXJlMlRhcmdldFBhcmFtcxgQIAMoBRIeChZDaGFyUHJvcENvbXBhcmUy\r\n            VGFyZ2V0GBEgAygFEhsKE0NvbnRhaW5zQnVmQ2F0ZWdvcnkYEiADKAUSHQoV\r\n            VW5Db250YWluc0J1ZkNhdGVnb3J5GBMgAygFEhQKDENvbnRhaW5CdWZJRBgU\r\n            IAEoBRIWCg5VbkNvbnRhaW5CdWZJRBgVIAEoBRIRCglIcFBlcmNlbnQYFiAD\r\n            KAUSEAoIU29ydFByb3AYFyABKAUSEQoJU29ydE9yZGVyGBggASgFEiUKHUNv\r\n            bnRhaW5CdWZJREFuZElzQXR0YWNoQnlTZWxmGBkgASgFEicKH1VuQ29udGFp\r\n            bkJ1ZklEQW5kSXNBdHRhY2hCeVNlbGYYGiABKAUSJwofSXNDaGVja1Rhcmdl\r\n            dEJlQXR0YWNrRGFtYWdlRmxhZxgbIAEoCBIkChxUYXJnZXRCZUF0dGFja0Rh\r\n            bWFnZUZsYWdDb25kGBwgASgFEiQKHFRhcmdldEJlQXR0YWNrRGFtYWdlU2tp\r\n            bGxTcmMYHSABKAUSHwoXU3VtTnVtYmVyT2ZTa2lsbE5vdEluQ0QYHiADKAUS\r\n            KgoiSW5DdXJyZW50Q29udGV4dFNraWxsQWZmZWN0VGFyZ2V0cxgfIAEoBRIZ\r\n            ChFJc0FjdGlvbkluaXRpYXRvchggIAEoBRIlCh1UYXJnZXRJc0NvdW50bGVz\r\n            c1RpZXNFbmRwb2ludBghIAEoBRI0CixJbkN1cnJlbnRDb250ZXh0U2tpbGxF\r\n            eHRyYUxvZ2ljQWZmZWN0VGFyZ2V0cxgiIAEoBRInCh9JbkN1cnJlbnRDb250\r\n            ZXh0U2tpbGxHcmlkU2VsZWN0GCMgASgFEhMKC0lzQWN0aW9uRW5kGCQgASgF\r\n            EioKIklzQmVoaW5kTWVXaGVuRGlyZWN0aW9uU2tpbGxBdHRhY2sYJSABKAUS\r\n            HAoUU3VtTnVtYmVyT2ZTa2lsbEluQ0QYJiADKAUSIgoaVGFyZ2V0SXNTcmNB\r\n            Y3Rvck9mVGhpc0J1ZmYYJyABKAUSHAoUU2V0QnVmU3JjQXNGaWx0ZXJTcmMY\r\n            KCABKAUSEgoKSWdub3JlRGVhZBgpIAEoCBIVCg1TaWduUmVzdHJhaW50GCog\r\n            ASgFEhwKFENvbnRhaW5CdWZJREFuZExldmVsGCsgAygFYgZwcm90bzM="), new FileDescriptor[2]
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
