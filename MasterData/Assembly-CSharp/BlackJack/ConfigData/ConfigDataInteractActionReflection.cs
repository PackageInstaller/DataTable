using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInteractActionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInteractActionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhSW50ZXJhY3RBY3Rpb24ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIm0KGENvbmZpZ0RhdGFJbnRlcmFjdEFjdGlvbhIKCgJJRBgC\r\n            IAEoBRIMCgROYW1lGAMgASgJEg0KBVNvdW5kGAQgASgJEgwKBFRpbWUYBSAB\r\n            KAISGgoSVmFsaWRTdGF5QW5pbWF0aW9uGAYgAygJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInteractAction), ConfigDataInteractAction.Parser, new string[5] { "ID", "Name", "Sound", "Time", "ValidStayAnimation" }, null, null, null)
		}));
	}
}
