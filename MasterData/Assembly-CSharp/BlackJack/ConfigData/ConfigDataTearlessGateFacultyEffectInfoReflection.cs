using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFacultyEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFacultyEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhVGVhcmxlc3NHYXRlRmFjdWx0eUVmZmVjdEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIsgBCidDb25maWdEYXRhVGVhcmxl\r\n            c3NHYXRlRmFjdWx0eUVmZmVjdEluZm8SCgoCSUQYAiABKAUSQwoIRnVuY1R5\r\n            cGUYAyABKA4yMS5CbGFja0phY2suQ29uZmlnRGF0YS5UZWFybGVzc0dhdGVG\r\n            YWN1bHR5RnVuY1R5cGUSCgoCUDEYBCABKAUSCgoCUDIYBSABKAUSDAoESWNv\r\n            bhgGIAEoCRISCgpOYW1lU3RyS2V5GAcgASgJEhIKCkRlc2NTdHJLZXkYCCAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFacultyEffectInfo), ConfigDataTearlessGateFacultyEffectInfo.Parser, new string[7] { "ID", "FuncType", "P1", "P2", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
