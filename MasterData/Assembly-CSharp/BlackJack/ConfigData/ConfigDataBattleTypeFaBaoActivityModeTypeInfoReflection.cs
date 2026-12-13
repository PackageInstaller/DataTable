using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleTypeFaBaoActivityModeTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleTypeFaBaoActivityModeTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjNDb25maWdEYXRhQmF0dGxlVHlwZUZhQmFvQWN0aXZpdHlNb2RlVHlwZUlu\r\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\r\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIn4KLUNvbmZpZ0RhdGFC\r\n            YXR0bGVUeXBlRmFCYW9BY3Rpdml0eU1vZGVUeXBlSW5mbxIKCgJJRBgCIAEo\r\n            BRJBCgxBY3Rpdml0eU1vZGUYAyABKA4yKy5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5GYUJhb0FjdGl2aXR5TW9kZVR5cGViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleTypeFaBaoActivityModeTypeInfo), ConfigDataBattleTypeFaBaoActivityModeTypeInfo.Parser, new string[2] { "ID", "ActivityMode" }, null, null, null)
		}));
	}
}
