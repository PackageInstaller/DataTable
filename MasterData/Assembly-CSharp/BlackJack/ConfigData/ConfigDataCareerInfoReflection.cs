using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCareerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCareerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChpDb25maWdEYXRhQ2FyZWVySW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\n            cHJvdG8irwEKFENvbmZpZ0RhdGFDYXJlZXJJbmZvEgoKAklEGAIgASgFEhYK\n            Dk5vcm1hbEljb25QYXRoGAMgASgJEhYKDkJhdHRsZUljb25QYXRoGAQgASgJ\n            EhQKDFJlY3RJY29uUGF0aBgFIAEoCRIYChBTaG93RGVzY0luQmF0dGxlGAYg\n            ASgIEhIKCk5hbWVTdHJLZXkYByABKAkSFwoPRGVzY3JpYmxlU3RyS2V5GAgg\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCareerInfo), ConfigDataCareerInfo.Parser, new string[7] { "ID", "NormalIconPath", "BattleIconPath", "RectIconPath", "ShowDescInBattle", "NameStrKey", "DescribleStrKey" }, null, null, null)
		}));
	}
}
