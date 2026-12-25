using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrosswordAnswerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrosswordAnswerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQ3Jvc3N3b3JkQW5zd2VySW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ieQodQ29uZmlnRGF0YUNyb3Nzd29yZEFuc3dlcklu\r\n            Zm8SCgoCSUQYAiABKAUSDQoFTWFwSWQYAyABKAUSPQoKQW5zd2VyTGlzdBgE\r\n            IAMoCzIpLkJsYWNrSmFjay5Db25maWdEYXRhLkNyb3Nzd29yZEFuc3dlcklu\r\n            Zm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordAnswerInfo), ConfigDataCrosswordAnswerInfo.Parser, new string[3] { "ID", "MapId", "AnswerList" }, null, null, null)
		}));
	}
}
