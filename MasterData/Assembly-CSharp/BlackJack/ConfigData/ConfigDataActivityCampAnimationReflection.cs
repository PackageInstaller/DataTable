using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityCampAnimationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityCampAnimationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQWN0aXZpdHlDYW1wQW5pbWF0aW9uLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJTCh9Db25maWdEYXRhQWN0aXZpdHlDYW1wQW5p\r\n            bWF0aW9uEgoKAklEGAIgASgFEgwKBE5hbWUYAyABKAkSFgoOUGhhc2VBbmlt\r\n            YXRpb24YBCADKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityCampAnimation), ConfigDataActivityCampAnimation.Parser, new string[3] { "ID", "Name", "PhaseAnimation" }, null, null, null)
		}));
	}
}
