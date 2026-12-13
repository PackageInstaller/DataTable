using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerChooseEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerChooseEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQ2xpbWJUb3dlckNob29zZUVmZmVjdEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIr8BCiRDb25maWdEYXRhQ2xpbWJUb3dl\r\n            ckNob29zZUVmZmVjdEluZm8SCgoCSUQYAiABKAUSEgoKUHJlRXZlbnRJZBgD\r\n            IAEoBRI+CgRUeXBlGAQgASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xp\r\n            bWJUb3dlckNob29zZUVmZmVjdFR5cGUSCgoCUDEYBSABKAUSCgoCUDIYBiAB\r\n            KAUSCgoCUDMYByABKAUSEwoLUG9zdEV2ZW50SWQYCCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerChooseEffectInfo), ConfigDataClimbTowerChooseEffectInfo.Parser, new string[7] { "ID", "PreEventId", "Type", "P1", "P2", "P3", "PostEventId" }, null, null, null)
		}));
	}
}
