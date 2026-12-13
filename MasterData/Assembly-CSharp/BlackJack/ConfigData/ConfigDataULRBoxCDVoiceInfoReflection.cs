using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataULRBoxCDVoiceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataULRBoxCDVoiceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhVUxSQm94Q0RWb2ljZUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIqMBChtDb25maWdEYXRhVUxSQm94Q0RWb2ljZUluZm8S\r\n            CgoCSUQYAiABKAUSOgoJVm9pY2VUeXBlGAMgASgOMicuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuVUxSQm94Q0RWb2ljZVR5cGUSEgoKVm9pY2VBc3NldBgEIAEo\r\n            CRITCgtWb2ljZUxlbmd0aBgFIAEoBRITCgtUaXRsZVN0cktleRgGIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRBoxCDVoiceInfo), ConfigDataULRBoxCDVoiceInfo.Parser, new string[5] { "ID", "VoiceType", "VoiceAsset", "VoiceLength", "TitleStrKey" }, null, null, null)
		}));
	}
}
