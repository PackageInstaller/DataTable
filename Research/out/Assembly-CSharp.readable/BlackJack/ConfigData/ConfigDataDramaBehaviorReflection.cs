using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDramaBehaviorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDramaBehaviorReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRHJhbWFCZWhhdmlvci5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8irAUKF0NvbmZpZ0RhdGFEcmFtYUJlaGF2aW9yEgoKAklEGAIg\r\n            ASgFEhkKEUNoYXJhY3Rlck1vcnBoSWRzGAMgASgFEhgKEENoYXJhY3RlclNo\r\n            b3dJZHMYBCADKAUSHQoVRXh0cmFEcmFtYUJlaGF2aW9ySWRzGAUgAygFEhEK\r\n            CVNob3dGbGFzaBgGIAEoCBIUCgxSZXR1cm5Ub0lkbGUYByABKAgSDAoEUGF0\r\n            aBgIIAEoCRIRCglBbmltYXRpb24YCSABKAkSFAoMQW5pbWF0aW9uXzNDGAog\r\n            ASgJEhIKCkNhc3RFZmZlY3QYCyADKAUSEwoLT25IaXRFZmZlY3QYDCADKAUS\r\n            EgoKRmx5T2JqZXRJZBgNIAMoBRIXCg9CbG9vZERhbWFnZVNob3cYDiADKAUS\r\n            EgoKU2tpbGxTb3VuZBgPIAEoBRI2CgxBdHRhY2tXZWFwb24YECADKA4yIC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5XZWFwb25UeXBlEjoKC0F0dGFja0FuZ2xl\r\n            GBEgAygOMiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQXR0YWNrQW5nbGVUeXBl\r\n            EkAKDkF0dGFja1N0cmVuZ3RoGBIgAygOMiguQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuQXR0YWNrU3RyZW5ndGhUeXBlEhMKC1N0YXJ0RWZmZWN0GBMgASgFEhQK\r\n            DFN1bW1vbkVmZmVjdBgUIAEoBRIhChlTa2lsbEFubm91bmNlM0NUaW1lbGlu\r\n            ZUlkGBUgASgFEiUKHU11bHRpUGVyZm9ybURyYW1hQmVoYXZpb3JMaXN0GBYg\r\n            AygFEh4KFkRyYW1hT25Ta2lsbFN0YWdlU3RhcnQYFyABKAkSHAoURHJhbWFP\r\n            blNraWxsU3RhZ2VFbmQYGCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDramaBehavior), ConfigDataDramaBehavior.Parser, new string[23]
			{
				"ID", "CharacterMorphIds", "CharacterShowIds", "ExtraDramaBehaviorIds", "ShowFlash", "ReturnToIdle", "Path", "Animation", "Animation_3C", "CastEffect",
				"OnHitEffect", "FlyObjetId", "BloodDamageShow", "SkillSound", "AttackWeapon", "AttackAngle", "AttackStrength", "StartEffect", "SummonEffect", "SkillAnnounce3CTimelineId",
				"MultiPerformDramaBehaviorList", "DramaOnSkillStageStart", "DramaOnSkillStageEnd"
			}, null, null, null)
		}));
	}
}
