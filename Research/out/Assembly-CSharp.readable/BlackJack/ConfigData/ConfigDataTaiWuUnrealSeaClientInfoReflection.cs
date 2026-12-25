using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuUnrealSeaClientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuUnrealSeaClientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhVGFpV3VVbnJlYWxTZWFDbGllbnRJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJnCiJDb25maWdEYXRhVGFpV3VVbnJlYWxT\r\n            ZWFDbGllbnRJbmZvEgoKAklEGAIgASgFEg4KBk1hcElkcxgDIAMoBRIUCgxN\r\n            YXBOb2RlUGF0aHMYBCADKAkSDwoHTm9kZUlkcxgFIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuUnrealSeaClientInfo), ConfigDataTaiWuUnrealSeaClientInfo.Parser, new string[4] { "ID", "MapIds", "MapNodePaths", "NodeIds" }, null, null, null)
		}));
	}
}
