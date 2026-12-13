using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiCollectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiCollectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhVGlhbkRpQ29sbGVjdEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIqkBChtDb25maWdEYXRhVGlhbkRpQ29sbGVjdEluZm8S\n            CgoCSUQYAiABKAUSEgoKTmV3U2VjdGlvbhgDIAEoCRI8Cg9VbkxvY2tDb25k\n            aXRpb24YBCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25J\n            bmZvEhIKCkRlc2NTdHJLZXkYBSABKAkSGAoQVW5sb2NrRGVzY1N0cktleRgG\n            IAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiCollectInfo), ConfigDataTianDiCollectInfo.Parser, new string[5] { "ID", "NewSection", "UnLockCondition", "DescStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
