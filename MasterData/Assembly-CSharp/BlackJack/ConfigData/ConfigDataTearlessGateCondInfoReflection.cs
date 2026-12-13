using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhVGVhcmxlc3NHYXRlQ29uZEluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIsEBCh5Db25maWdEYXRhVGVhcmxlc3NHYXRlQ29u\n            ZEluZm8SCgoCSUQYAiABKAUSPAoIQ29uZFR5cGUYAyABKA4yKi5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5UZWFybGVzc0dhdGVDb25kVHlwZRIKCgJQMRgEIAEo\n            BRIKCgJQMhgFIAEoBRISCgpUYXJnZXRUeXBlGAYgASgFEhMKC0NvbXBhcmVU\n            eXBlGAcgASgFEhQKDENvbXBhcmVWYWx1ZRgIIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateCondInfo), ConfigDataTearlessGateCondInfo.Parser, new string[7] { "ID", "CondType", "P1", "P2", "TargetType", "CompareType", "CompareValue" }, null, null, null)
		}));
	}
}
