using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouBossChallengeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouBossChallengeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhWGl5b3VCb3NzQ2hhbGxlbmdlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i2QEKIENvbmZpZ0RhdGFYaXlvdUJvc3NDaGFs\r\n            bGVuZ2VJbmZvEgoKAklEGAIgASgFEhIKClNob3dCb3NzSWQYAyABKAUSFQoN\r\n            QmF0dGxlU2NlbmVJZBgEIAEoBRISCgpVbmxvY2tEYXlzGAUgASgFEj0KDURh\r\n            bWFnZVJld2FyZHMYBiADKAsyJi5CbGFja0phY2suQ29uZmlnRGF0YS5EYW1h\r\n            Z2VSZXdhcmRJbmZvEhIKCk5hbWVTdHJLZXkYByABKAkSFwoPVW5sb2NrVGlw\r\n            U3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouBossChallengeInfo), ConfigDataXiyouBossChallengeInfo.Parser, new string[7] { "ID", "ShowBossId", "BattleSceneId", "UnlockDays", "DamageRewards", "NameStrKey", "UnlockTipStrKey" }, null, null, null)
		}));
	}
}
