using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEightDiagramEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEightDiagramEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhRWlnaHREaWFncmFtRW50cnlJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKuAQofQ29uZmlnRGF0YUVpZ2h0RGlhZ3JhbUVu\n            dHJ5SW5mbxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEhIKCkFz\n            c2lzdExpc3QYBCADKAUSEQoJTGV2ZWxMaXN0GAUgAygFEh0KFUFzc2lzdExv\n            Y2tFZmZlY3RWYWx1ZRgGIAMoBRIRCglIYXJkTGV2ZWwYByABKAUSEgoKTmFt\n            ZVN0cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEightDiagramEntryInfo), ConfigDataEightDiagramEntryInfo.Parser, new string[7] { "ID", "ActivityId", "AssistList", "LevelList", "AssistLockEffectValue", "HardLevel", "NameStrKey" }, null, null, null)
		}));
	}
}
