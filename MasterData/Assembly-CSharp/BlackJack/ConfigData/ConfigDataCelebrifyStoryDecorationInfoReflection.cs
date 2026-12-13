using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStoryDecorationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStoryDecorationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlEZWNvcmF0aW9uSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imAEKJkNvbmZpZ0RhdGFDZWxlYnJp\n            ZnlTdG9yeURlY29yYXRpb25JbmZvEgoKAklEGAIgASgFEkoKDkRlY29yYXRp\n            b25UeXBlGAMgASgOMjIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2VsZWJyaWZ5\n            U3RvcnlPcmlnaW5Qcm9wVHlwZRIWCg5SZXF1aXJlZFBvaW50cxgEIAMoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryDecorationInfo), ConfigDataCelebrifyStoryDecorationInfo.Parser, new string[3] { "ID", "DecorationType", "RequiredPoints" }, null, null, null)
		}));
	}
}
