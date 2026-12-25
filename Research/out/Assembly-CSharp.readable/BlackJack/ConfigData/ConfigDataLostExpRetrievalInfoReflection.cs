using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataLostExpRetrievalInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataLostExpRetrievalInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhTG9zdEV4cFJldHJpZXZhbEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvInQKHkNvbmZpZ0RhdGFMb3N0RXhwUmV0cmlldmFs\r\n            SW5mbxIKCgJJRBgCIAEoBRIQCghNaW5MZXZlbBgDIAEoBRIQCghNYXhMZXZl\r\n            bBgEIAEoBRIiChpFYWNoTG9zdERheUV4cFJld2FyZERyb3BJZBgFIAMoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataLostExpRetrievalInfo), ConfigDataLostExpRetrievalInfo.Parser, new string[4] { "ID", "MinLevel", "MaxLevel", "EachLostDayExpRewardDropId" }, null, null, null)
		}));
	}
}
