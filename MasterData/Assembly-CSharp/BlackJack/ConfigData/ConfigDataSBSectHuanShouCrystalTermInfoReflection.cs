using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalTermInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalTermInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybUluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIvwCCidDb25maWdEYXRhU0JTZWN0\n            SHVhblNob3VDcnlzdGFsVGVybUluZm8SCgoCSUQYAiABKAUSSwoJVGVybUdy\n            b3VwGAMgASgOMjguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU0JTZWN0SHVhblNo\n            b3VDcnlzdGFsVGVybUdyb3VwVHlwZRJNCgxUZXJtRnVuY1R5cGUYBCABKA4y\n            Ny5CbGFja0phY2suQ29uZmlnRGF0YS5TQlNlY3RIdWFuU2hvdUNyeXN0YWxU\n            ZXJtRnVuY1R5cGUSTAoTU3BlY2lmaWNDcnlzdGFsVHlwZRgFIAEoDjIvLkJs\n            YWNrSmFjay5Db25maWdEYXRhLlNCU2VjdEh1YW5TaG91Q3J5c3RhbFR5cGUS\n            FAoMUmFuZG9tV2VpZ2h0GAYgASgFEhcKD0xldmVsRWZmZWN0TGlzdBgHIAMo\n            BRISCgpEZXNjU3RyS2V5GAggASgJEhgKEERlc2NGb3JOdW1TdHJLZXkYCSAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermInfo), ConfigDataSBSectHuanShouCrystalTermInfo.Parser, new string[8] { "ID", "TermGroup", "TermFuncType", "SpecificCrystalType", "RandomWeight", "LevelEffectList", "DescStrKey", "DescForNumStrKey" }, null, null, null)
		}));
	}
}
