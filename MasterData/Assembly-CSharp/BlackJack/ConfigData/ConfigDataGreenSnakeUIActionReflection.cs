using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGreenSnakeUIActionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGreenSnakeUIActionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhR3JlZW5TbmFrZVVJQWN0aW9uLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKDAQocQ29uZmlnRGF0YUdyZWVuU25ha2VVSUFjdGlv\n            bhIKCgJJRBgCIAEoBRITCgtCZ0FuaW1hdGlvbhgDIAEoCRIVCg1Gb250QW5p\n            bWF0aW9uGAQgASgJEhQKDExlZnRBY3RvclJlcxgFIAEoCRIVCg1SaWdodEFj\n            dG9yUmVzGAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGreenSnakeUIAction), ConfigDataGreenSnakeUIAction.Parser, new string[5] { "ID", "BgAnimation", "FontAnimation", "LeftActorRes", "RightActorRes" }, null, null, null)
		}));
	}
}
