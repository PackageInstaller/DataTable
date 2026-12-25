using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhU2tpbGxFeHRJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byJcChZDb25maWdEYXRhU2tpbGxFeHRJbmZvEgoKAklEGAIgASgF\r\n            EhcKD0dyaWRTZWxlY3RQYXJhbRgDIAMoBRIdChVDYXN0VGFyZ2V0RmlsdGVy\r\n            UGFyYW0YBCADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillExtInfo), ConfigDataSkillExtInfo.Parser, new string[3] { "ID", "GridSelectParam", "CastTargetFilterParam" }, null, null, null)
		}));
	}
}
