using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowBlessInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowBlessInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhQmFja0Zsb3dCbGVzc0luZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIrsBChtDb25maWdEYXRhQmFja0Zsb3dCbGVzc0luZm8S\n            CgoCSUQYAiABKAUSOwoHRnVuVHlwZRgDIAEoDjIqLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkJhY2tGbG93Qmxlc3NGdW5UeXBlEhEKCUFzc2lzdElkcxgEIAMo\n            BRJAChFDb25kaXRpb25zRm9yT3BlbhgFIAMoCzIlLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkJGQmxlc3NDb25kSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowBlessInfo), ConfigDataBackFlowBlessInfo.Parser, new string[4] { "ID", "FunType", "AssistIds", "ConditionsForOpen" }, null, null, null)
		}));
	}
}
