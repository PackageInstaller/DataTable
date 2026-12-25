using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampDiaryScenarioGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampDiaryScenarioGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2FtcERpYXJ5U2NlbmFyaW9Hcm91cC5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ingEKIENvbmZpZ0RhdGFDYW1wRGlhcnlTY2Vu\r\n            YXJpb0dyb3VwEgoKAklEGAIgASgFEi4KBUdyb3VwGAMgAygLMh8uQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuR3JvdXBJbmZvEg4KBlJld2FyZBgEIAEoBRIaChJD\r\n            b21wbGV0ZUV2ZW50R3JvdXAYBSABKAgSEgoKTmFtZVN0cktleRgGIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampDiaryScenarioGroup), ConfigDataCampDiaryScenarioGroup.Parser, new string[5] { "ID", "Group", "Reward", "CompleteEventGroup", "NameStrKey" }, null, null, null)
		}));
	}
}
