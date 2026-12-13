using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenBattleSceneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenBattleSceneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhRmVuZ1NoZW5CYXR0bGVTY2VuZUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvInwKIUNvbmZpZ0RhdGFGZW5nU2hlbkJhdHRs\n            ZVNjZW5lSW5mbxIKCgJJRBgCIAEoBRIPCgdNb25zdGVyGAMgASgFEhQKDE1v\n            bnN0ZXJMZXZlbBgEIAEoBRIQCghEaWFsb2dJZBgFIAEoBRISCgpEZXNjU3Ry\n            S2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenBattleSceneInfo), ConfigDataFengShenBattleSceneInfo.Parser, new string[5] { "ID", "Monster", "MonsterLevel", "DialogId", "DescStrKey" }, null, null, null)
		}));
	}
}
