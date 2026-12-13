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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlEZWNvcmF0aW9uSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imAEKJkNvbmZpZ0RhdGFDZWxlYnJp\r\n            ZnlTdG9yeURlY29yYXRpb25JbmZvEgoKAklEGAIgASgFEkoKDkRlY29yYXRp\r\n            b25UeXBlGAMgASgOMjIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2VsZWJyaWZ5\r\n            U3RvcnlPcmlnaW5Qcm9wVHlwZRIWCg5SZXF1aXJlZFBvaW50cxgEIAMoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStoryDecorationInfo), ConfigDataCelebrifyStoryDecorationInfo.Parser, new string[3] { "ID", "DecorationType", "RequiredPoints" }, null, null, null)
		}));
	}
}
