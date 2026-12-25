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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIvwCCidDb25maWdEYXRhU0JTZWN0\r\n            SHVhblNob3VDcnlzdGFsVGVybUluZm8SCgoCSUQYAiABKAUSSwoJVGVybUdy\r\n            b3VwGAMgASgOMjguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU0JTZWN0SHVhblNo\r\n            b3VDcnlzdGFsVGVybUdyb3VwVHlwZRJNCgxUZXJtRnVuY1R5cGUYBCABKA4y\r\n            Ny5CbGFja0phY2suQ29uZmlnRGF0YS5TQlNlY3RIdWFuU2hvdUNyeXN0YWxU\r\n            ZXJtRnVuY1R5cGUSTAoTU3BlY2lmaWNDcnlzdGFsVHlwZRgFIAEoDjIvLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLlNCU2VjdEh1YW5TaG91Q3J5c3RhbFR5cGUS\r\n            FAoMUmFuZG9tV2VpZ2h0GAYgASgFEhcKD0xldmVsRWZmZWN0TGlzdBgHIAMo\r\n            BRISCgpEZXNjU3RyS2V5GAggASgJEhgKEERlc2NGb3JOdW1TdHJLZXkYCSAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermInfo), ConfigDataSBSectHuanShouCrystalTermInfo.Parser, new string[8] { "ID", "TermGroup", "TermFuncType", "SpecificCrystalType", "RandomWeight", "LevelEffectList", "DescStrKey", "DescForNumStrKey" }, null, null, null)
		}));
	}
}
