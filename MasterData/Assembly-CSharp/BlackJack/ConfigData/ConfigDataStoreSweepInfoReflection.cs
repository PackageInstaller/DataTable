using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStoreSweepInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStoreSweepInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhU3RvcmVTd2VlcEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIpMCChhDb25maWdEYXRhU3RvcmVTd2VlcEluZm8SCgoCSUQY\n            AiABKAUSOgoNT3BlbkNvbmRpdGlvbhgDIAMoCzIjLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkNvbmRpdGlvbkluZm8SOwoLR2FtZUZ1blR5cGUYBCABKA4yJi5C\n            bGFja0phY2suQ29uZmlnRGF0YS5HYW1lRnVuY3Rpb25UeXBlEhEKCVVzZUVu\n            ZXJneRgFIAEoBRIOCgZEcm9wSWQYBiABKAUSEQoJUGxheWVyRXhwGAcgASgF\n            Eg8KB0NoYXJFeHAYCCABKAUSEgoKTmFtZVN0cktleRgJIAEoCRIXCg9Vbmxv\n            Y2tUaXBTdHJLZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStoreSweepInfo), ConfigDataStoreSweepInfo.Parser, new string[9] { "ID", "OpenCondition", "GameFunType", "UseEnergy", "DropId", "PlayerExp", "CharExp", "NameStrKey", "UnlockTipStrKey" }, null, null, null)
		}));
	}
}
