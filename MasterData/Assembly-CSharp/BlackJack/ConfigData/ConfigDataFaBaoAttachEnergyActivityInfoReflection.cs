using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoAttachEnergyActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoAttachEnergyActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhRmFCYW9BdHRhY2hFbmVyZ3lBY3Rpdml0eUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItoBCidDb25maWdEYXRhRmFCYW9B\r\n            dHRhY2hFbmVyZ3lBY3Rpdml0eUluZm8SCgoCSUQYAiABKAUSEgoKQWN0aXZp\r\n            dHlJZBgDIAEoBRJBCgxBY3Rpdml0eU1vZGUYBCABKA4yKy5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5GYUJhb0FjdGl2aXR5TW9kZVR5cGUSDgoGUGFyYW1zGAUg\r\n            AygFEhIKClN0YXJ0SG91cnMYBiABKAUSEAoIRW5kSG91cnMYByABKAUSFgoO\r\n            QXR0YWNoRW5lcmd5SWQYCCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoAttachEnergyActivityInfo), ConfigDataFaBaoAttachEnergyActivityInfo.Parser, new string[7] { "ID", "ActivityId", "ActivityMode", "Params", "StartHours", "EndHours", "AttachEnergyId" }, null, null, null)
		}));
	}
}
