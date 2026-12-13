using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterWeaponInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterWeaponInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQ2hhcmFjdGVyV2VhcG9uSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iYAodQ29uZmlnRGF0YUNoYXJhY3RlcldlYXBvbklu\n            Zm8SCgoCSUQYAiABKAUSFAoMU3RhcnRHcmFkZUlkGAMgASgFEh0KFU9wZW5T\n            bG90RW5oYW5jZUxldmVscxgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterWeaponInfo), ConfigDataCharacterWeaponInfo.Parser, new string[3] { "ID", "StartGradeId", "OpenSlotEnhanceLevels" }, null, null, null)
		}));
	}
}
