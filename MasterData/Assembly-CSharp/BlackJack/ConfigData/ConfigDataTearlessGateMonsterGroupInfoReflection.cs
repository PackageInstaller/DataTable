using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateMonsterGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateMonsterGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGVhcmxlc3NHYXRlTW9uc3Rlckdyb3VwSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iSgomQ29uZmlnRGF0YVRlYXJsZXNz\r\n            R2F0ZU1vbnN0ZXJHcm91cEluZm8SCgoCSUQYAiABKAUSFAoMQmF0dGxlRXZl\r\n            bnRzGAMgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateMonsterGroupInfo), ConfigDataTearlessGateMonsterGroupInfo.Parser, new string[2] { "ID", "BattleEvents" }, null, null, null)
		}));
	}
}
