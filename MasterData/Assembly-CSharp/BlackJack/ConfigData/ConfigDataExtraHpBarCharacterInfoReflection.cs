using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExtraHpBarCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExtraHpBarCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhRXh0cmFIcEJhckNoYXJhY3RlckluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIl0KIUNvbmZpZ0RhdGFFeHRyYUhwQmFyQ2hh\n            cmFjdGVySW5mbxIKCgJJRBgCIAEoBRIWCg5FeHRyYUhwQmFyTGlzdBgDIAMo\n            BRIUCgxFeHRyYUhwQnVmSWQYBCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExtraHpBarCharacterInfo), ConfigDataExtraHpBarCharacterInfo.Parser, new string[3] { "ID", "ExtraHpBarList", "ExtraHpBufId" }, null, null, null)
		}));
	}
}
