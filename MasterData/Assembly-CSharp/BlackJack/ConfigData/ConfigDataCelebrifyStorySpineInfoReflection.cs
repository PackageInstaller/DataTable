using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCelebrifyStorySpineInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCelebrifyStorySpineInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ2VsZWJyaWZ5U3RvcnlTcGluZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIkIKIUNvbmZpZ0RhdGFDZWxlYnJpZnlTdG9y\r\n            eVNwaW5lSW5mbxIKCgJJRBgCIAEoBRIRCglTcGluZVBhdGgYAyABKAliBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCelebrifyStorySpineInfo), ConfigDataCelebrifyStorySpineInfo.Parser, new string[2] { "ID", "SpinePath" }, null, null, null)
		}));
	}
}
