using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameTuneWorldVoiceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameTuneWorldVoiceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVUdW5lV29ybGRWb2ljZUluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIlsKKkNvbmZpZ0RhdGFTaW11\r\n            bGF0aW9uR2FtZVR1bmVXb3JsZFZvaWNlSW5mbxIKCgJJRBgCIAEoBRINCgVW\r\n            b2ljZRgDIAEoCRISCgpXb3JkU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameTuneWorldVoiceInfo), ConfigDataSimulationGameTuneWorldVoiceInfo.Parser, new string[3] { "ID", "Voice", "WordStrKey" }, null, null, null)
		}));
	}
}
