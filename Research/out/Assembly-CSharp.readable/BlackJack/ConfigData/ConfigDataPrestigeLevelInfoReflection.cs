using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPrestigeLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPrestigeLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhUHJlc3RpZ2VMZXZlbEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIs0BChtDb25maWdEYXRhUHJlc3RpZ2VMZXZlbEluZm8S\r\n            CgoCSUQYAiABKAUSOgoNUHJlc3RpZ2VMZXZlbBgDIAEoDjIjLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlByZXN0aWdlTGV2ZWwSEAoITWluVmFsdWUYBCABKAUS\r\n            EAoITWF4VmFsdWUYBSABKAUSDgoGQ29sb3JSGAYgASgFEg4KBkNvbG9yRxgH\r\n            IAEoBRIOCgZDb2xvckIYCCABKAUSEgoKTmFtZVN0cktleRgJIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPrestigeLevelInfo), ConfigDataPrestigeLevelInfo.Parser, new string[8] { "ID", "PrestigeLevel", "MinValue", "MaxValue", "ColorR", "ColorG", "ColorB", "NameStrKey" }, null, null, null)
		}));
	}
}
