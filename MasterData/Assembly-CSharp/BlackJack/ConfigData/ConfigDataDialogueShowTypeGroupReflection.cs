using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDialogueShowTypeGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDialogueShowTypeGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhRGlhbG9ndWVTaG93VHlwZUdyb3VwLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKBAQofQ29uZmlnRGF0YURpYWxvZ3VlU2hvd1R5\n            cGVHcm91cBIKCgJJRBgCIAEoBRJACgxDb250YWluVHlwZXMYAyADKA4yKi5C\n            bGFja0phY2suQ29uZmlnRGF0YS5EaWFsb2d1ZVNob3dUeXBlRW51bRIQCghU\n            YWxrSGlkZRgEIAEoCGIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDialogueShowTypeGroup), ConfigDataDialogueShowTypeGroup.Parser, new string[3] { "ID", "ContainTypes", "TalkHide" }, null, null, null)
		}));
	}
}
