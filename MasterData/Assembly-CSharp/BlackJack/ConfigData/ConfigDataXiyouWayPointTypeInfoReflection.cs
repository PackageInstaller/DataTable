using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouWayPointTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouWayPointTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhWGl5b3VXYXlQb2ludFR5cGVJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJjCh9Db25maWdEYXRhWGl5b3VXYXlQb2ludFR5\n            cGVJbmZvEgoKAklEGAIgASgFEgwKBEljb24YAyABKAkSEgoKTmFtZVN0cktl\n            eRgEIAEoCRISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouWayPointTypeInfo), ConfigDataXiyouWayPointTypeInfo.Parser, new string[4] { "ID", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
