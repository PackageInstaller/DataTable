using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhVGVhcmxlc3NHYXRlRWZmZWN0SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8irAEKIENvbmZpZ0RhdGFUZWFybGVzc0dhdGVF\r\n            ZmZlY3RJbmZvEgoKAklEGAIgASgFEkQKCkVmZmVjdFR5cGUYAyABKA4yMC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5UZWFybGVzc0dhdGVJdGVtRWZmZWN0VHlw\r\n            ZRIKCgJQMRgEIAEoBRIKCgJQMhgFIAEoBRIKCgJQMxgGIAMoBRISCgpDb25k\r\n            aXRpb25zGAcgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateEffectInfo), ConfigDataTearlessGateEffectInfo.Parser, new string[6] { "ID", "EffectType", "P1", "P2", "P3", "Conditions" }, null, null, null)
		}));
	}
}
