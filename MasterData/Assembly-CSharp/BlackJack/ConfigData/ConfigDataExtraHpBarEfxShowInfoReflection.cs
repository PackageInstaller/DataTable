using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExtraHpBarEfxShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExtraHpBarEfxShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRXh0cmFIcEJhckVmeFNob3dJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJsCh9Db25maWdEYXRhRXh0cmFIcEJhckVmeFNo\r\n            b3dJbmZvEgoKAklEGAIgASgFEg4KBkNoYXJJZBgDIAEoBRIOCgZJc1Nob3cY\r\n            BCABKAUSHQoVSHBCYXJFZnhTaG93Q29uZGl0aW9uGAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExtraHpBarEfxShowInfo), ConfigDataExtraHpBarEfxShowInfo.Parser, new string[4] { "ID", "CharId", "IsShow", "HpBarEfxShowCondition" }, null, null, null)
		}));
	}
}
