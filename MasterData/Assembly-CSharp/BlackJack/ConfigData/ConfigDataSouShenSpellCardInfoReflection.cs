using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenSpellCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenSpellCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU291U2hlblNwZWxsQ2FyZEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqYDCh5Db25maWdEYXRhU291U2hlblNwZWxsQ2Fy\r\n            ZEluZm8SCgoCSUQYAiABKAUSEwoLQ2FyZEVmZmVjdHMYAyADKAUSEAoISGFu\r\n            ZEJ1ZnMYBCADKAUSGQoRVXNlQ2FyZFNlbGVjdENvbmQYBSABKAgSSAoPR3Jp\r\n            ZFNlbGVjdENvbmRzGAYgAygOMi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU291\r\n            U2hlbkNhcmRTZWxlY3RHcmlkVHlwZRJOChFTZWxlY3RUYXJnZXRDb25kcxgH\r\n            IAMoCzIzLkJsYWNrSmFjay5Db25maWdEYXRhLlNwZWxsQ2FyZFNlbGVjdFRh\r\n            cmdldENvbmRJbmZvEjEKB0luaXRUYWcYCCABKA4yIC5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5Tb3VTaGVuVGFnEhwKFEVmZmVjdFR5cGVOYW1lU3RyS2V5GAkg\r\n            ASgJEhgKEEVmZmVjdE5hbWVTdHJLZXkYCiABKAkSGAoQRWZmZWN0RGVzY1N0\r\n            cktleRgLIAEoCRIXCg9SYW5nZURlc2NTdHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenSpellCardInfo), ConfigDataSouShenSpellCardInfo.Parser, new string[11]
			{
				"ID", "CardEffects", "HandBufs", "UseCardSelectCond", "GridSelectConds", "SelectTargetConds", "InitTag", "EffectTypeNameStrKey", "EffectNameStrKey", "EffectDescStrKey",
				"RangeDescStrKey"
			}, null, null, null)
		}));
	}
}
