using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceArcaneSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceArcaneSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhSW5uZXJGb3JjZUFyY2FuZVNraWxsSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ixQMKI0NvbmZpZ0RhdGFJbm5lckZvcmNl\r\n            QXJjYW5lU2tpbGxJbmZvEgoKAklEGAIgASgFEg8KB1NraWxsSWQYAyABKAUS\r\n            EwoLQ2hhcmFjdGVySWQYBCABKAUSEAoISXNBY3RpdmUYBSABKAgSDgoGU2tp\r\n            bGwxGAYgASgFEhEKCUlzQWN0aXZlMRgHIAEoCBJBCg9OZWVkUHJvcGVydGll\r\n            czEYCCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5Db21tb25Qcm9wZXJ0\r\n            eUluZm8SHAoUTmVlZElubmVyRm9yY2VQb2ludDEYCSABKAUSNwoPU2tpbGxN\r\n            YXRlcmlhbHMxGAogAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUlu\r\n            Zm8SDgoGU2tpbGwyGAsgASgFEhEKCUlzQWN0aXZlMhgMIAEoCBJBCg9OZWVk\r\n            UHJvcGVydGllczIYDSADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5Db21t\r\n            b25Qcm9wZXJ0eUluZm8SNwoPU2tpbGxNYXRlcmlhbHMyGA4gAygLMh4uQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceArcaneSkillInfo), ConfigDataInnerForceArcaneSkillInfo.Parser, new string[13]
			{
				"ID", "SkillId", "CharacterId", "IsActive", "Skill1", "IsActive1", "NeedProperties1", "NeedInnerForcePoint1", "SkillMaterials1", "Skill2",
				"IsActive2", "NeedProperties2", "SkillMaterials2"
			}, null, null, null)
		}));
	}
}
