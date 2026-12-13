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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhVUxSQm94Q0RWb2ljZUluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIqMBChtDb25maWdEYXRhVUxSQm94Q0RWb2ljZUluZm8S\n            CgoCSUQYAiABKAUSOgoJVm9pY2VUeXBlGAMgASgOMicuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuVUxSQm94Q0RWb2ljZVR5cGUSEgoKVm9pY2VBc3NldBgEIAEo\n            CRITCgtWb2ljZUxlbmd0aBgFIAEoBRITCgtUaXRsZVN0cktleRgGIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRBoxCDVoiceInfo), ConfigDataULRBoxCDVoiceInfo.Parser, new string[5] { "ID", "VoiceType", "VoiceAsset", "VoiceLength", "TitleStrKey" }, null, null, null)
		}));
	}
}
