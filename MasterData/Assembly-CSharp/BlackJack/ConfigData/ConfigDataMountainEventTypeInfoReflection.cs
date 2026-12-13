using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainEventTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainEventTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhTW91bnRhaW5FdmVudFR5cGVJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJnCh9Db25maWdEYXRhTW91bnRhaW5FdmVudFR5\n            cGVJbmZvEgoKAklEGAIgASgFEhAKCEljb25QYXRoGAMgASgJEhIKCk5hbWVT\n            dHJLZXkYBCABKAkSEgoKRGVzY1N0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainEventTypeInfo), ConfigDataMountainEventTypeInfo.Parser, new string[4] { "ID", "IconPath", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
