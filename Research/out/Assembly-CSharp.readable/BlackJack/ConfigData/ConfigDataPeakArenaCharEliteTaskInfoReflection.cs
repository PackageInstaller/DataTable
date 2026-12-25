using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaCharEliteTaskInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaCharEliteTaskInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhUGVha0FyZW5hQ2hhckVsaXRlVGFza0luZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIroBCiRDb25maWdEYXRhUGVha0FyZW5h\r\n            Q2hhckVsaXRlVGFza0luZm8SCgoCSUQYAiABKAUSQgoIVGFza1R5cGUYAyAB\r\n            KA4yMC5CbGFja0phY2suQ29uZmlnRGF0YS5QZWFrQXJlbmFDaGFyRWxpdGVU\r\n            YXNrVHlwZRIRCglUYXJnZXROdW0YBCADKAUSFwoPR2l2ZUVsaXRlUG9pbnRz\r\n            GAUgAygFEhYKDkRlc2NyaXB0U3RyS2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaCharEliteTaskInfo), ConfigDataPeakArenaCharEliteTaskInfo.Parser, new string[5] { "ID", "TaskType", "TargetNum", "GiveElitePoints", "DescriptStrKey" }, null, null, null)
		}));
	}
}
