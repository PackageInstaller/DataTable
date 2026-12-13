using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrosswordActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrosswordActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQ3Jvc3N3b3JkQWN0aXZpdHlJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJPCh9Db25maWdEYXRhQ3Jvc3N3b3JkQWN0aXZp\n            dHlJbmZvEgoKAklEGAIgASgFEhAKCExldmVsSWRzGAMgAygFEg4KBk1hcElk\n            cxgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordActivityInfo), ConfigDataCrosswordActivityInfo.Parser, new string[3] { "ID", "LevelIds", "MapIds" }, null, null, null)
		}));
	}
}
