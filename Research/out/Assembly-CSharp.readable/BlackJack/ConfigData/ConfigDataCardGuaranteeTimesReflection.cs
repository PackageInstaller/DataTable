using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardGuaranteeTimesReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardGuaranteeTimesReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQ2FyZEd1YXJhbnRlZVRpbWVzLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJYChxDb25maWdEYXRhQ2FyZEd1YXJhbnRlZVRpbWVz\r\n            EgoKAklEGAIgASgFEiwKBVRpbWVzGAMgAygLMh0uQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuSW50UGFpcmIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardGuaranteeTimes), ConfigDataCardGuaranteeTimes.Parser, new string[2] { "ID", "Times" }, null, null, null)
		}));
	}
}
