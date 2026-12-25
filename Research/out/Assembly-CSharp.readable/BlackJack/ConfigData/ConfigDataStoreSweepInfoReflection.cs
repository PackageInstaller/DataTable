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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhU3RvcmVTd2VlcEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIpMCChhDb25maWdEYXRhU3RvcmVTd2VlcEluZm8SCgoCSUQY\r\n            AiABKAUSOgoNT3BlbkNvbmRpdGlvbhgDIAMoCzIjLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNvbmRpdGlvbkluZm8SOwoLR2FtZUZ1blR5cGUYBCABKA4yJi5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5HYW1lRnVuY3Rpb25UeXBlEhEKCVVzZUVu\r\n            ZXJneRgFIAEoBRIOCgZEcm9wSWQYBiABKAUSEQoJUGxheWVyRXhwGAcgASgF\r\n            Eg8KB0NoYXJFeHAYCCABKAUSEgoKTmFtZVN0cktleRgJIAEoCRIXCg9Vbmxv\r\n            Y2tUaXBTdHJLZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStoreSweepInfo), ConfigDataStoreSweepInfo.Parser, new string[9] { "ID", "OpenCondition", "GameFunType", "UseEnergy", "DropId", "PlayerExp", "CharExp", "NameStrKey", "UnlockTipStrKey" }, null, null, null)
		}));
	}
}
