using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeCharReplaceAniReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeCharReplaceAniReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhSG9tZUNoYXJSZXBsYWNlQW5pLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJXChxDb25maWdEYXRhSG9tZUNoYXJSZXBsYWNlQW5p\r\n            EgoKAklEGAIgASgFEhQKDE9yaWdpbkFjdGlvbhgDIAMoCRIVCg1SZXBsYWNl\r\n            QWN0aW9uGAQgAygJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeCharReplaceAni), ConfigDataHomeCharReplaceAni.Parser, new string[3] { "ID", "OriginAction", "ReplaceAction" }, null, null, null)
		}));
	}
}
