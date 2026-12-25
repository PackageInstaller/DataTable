using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAccumulateSelectCardActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAccumulateSelectCardActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhQWNjdW11bGF0ZVNlbGVjdENhcmRBY3Rpdml0eUluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvImIKKkNvbmZpZ0RhdGFBY2N1\r\n            bXVsYXRlU2VsZWN0Q2FyZEFjdGl2aXR5SW5mbxIKCgJJRBgCIAEoBRIUCgxT\r\n            dGFydFBoYXNlSWQYAyABKAUSEgoKRGVzY1N0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAccumulateSelectCardActivityInfo), ConfigDataAccumulateSelectCardActivityInfo.Parser, new string[3] { "ID", "StartPhaseId", "DescStrKey" }, null, null, null)
		}));
	}
}
