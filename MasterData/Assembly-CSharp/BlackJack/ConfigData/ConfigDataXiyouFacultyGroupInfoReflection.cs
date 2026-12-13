using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouFacultyGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouFacultyGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhWGl5b3VGYWN1bHR5R3JvdXBJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJPCh9Db25maWdEYXRhWGl5b3VGYWN1bHR5R3Jv\r\n            dXBJbmZvEgoKAklEGAIgASgFEgwKBEljb24YAyABKAkSEgoKTmFtZVN0cktl\r\n            eRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouFacultyGroupInfo), ConfigDataXiyouFacultyGroupInfo.Parser, new string[3] { "ID", "Icon", "NameStrKey" }, null, null, null)
		}));
	}
}
