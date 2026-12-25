using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityCampDreamShowOperationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityCampDreamShowOperationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhQWN0aXZpdHlDYW1wRHJlYW1TaG93T3BlcmF0aW9uLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJMCihDb25maWdEYXRhQWN0aXZp\r\n            dHlDYW1wRHJlYW1TaG93T3BlcmF0aW9uEgoKAklEGAIgASgFEhQKDE9wZXJh\r\n            dGlvbklEcxgDIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityCampDreamShowOperation), ConfigDataActivityCampDreamShowOperation.Parser, new string[2] { "ID", "OperationIDs" }, null, null, null)
		}));
	}
}
