using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerLimitatorInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerLimitatorInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ2xpbWJUb3dlckxpbWl0YXRvckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIocBCiFDb25maWdEYXRhQ2xpbWJUb3dlckxp\r\n            bWl0YXRvckluZm8SCgoCSUQYAiABKAUSRwoKRWZmZWN0VHlwZRgDIAEoDjIz\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNsaW1iVG93ZXJMaW1pdGF0b3JFZmZl\r\n            Y3RUeXBlEg0KBVBhcmFtGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerLimitatorInfo), ConfigDataClimbTowerLimitatorInfo.Parser, new string[3] { "ID", "EffectType", "Param" }, null, null, null)
		}));
	}
}
