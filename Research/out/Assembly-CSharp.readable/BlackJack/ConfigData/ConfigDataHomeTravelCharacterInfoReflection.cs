using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSG9tZVRyYXZlbENoYXJhY3RlckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIm8KIUNvbmZpZ0RhdGFIb21lVHJhdmVsQ2hh\r\n            cmFjdGVySW5mbxIKCgJJRBgCIAEoBRI+CgRUYWdzGAMgAygOMjAuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuSG9tZVRyYXZlbENoYXJhY3RlclRhZ1R5cGViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelCharacterInfo), ConfigDataHomeTravelCharacterInfo.Parser, new string[2] { "ID", "Tags" }, null, null, null)
		}));
	}
}
