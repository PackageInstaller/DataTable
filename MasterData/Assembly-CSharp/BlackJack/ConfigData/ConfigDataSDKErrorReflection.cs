using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSDKErrorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSDKErrorReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhU0RLRXJyb3IucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvIlEKEkNvbmZpZ0RhdGFTREtFcnJvchIKCgJJRBgCIAEoBRITCgtTdHJp\r\n            bmdFcnJvchgDIAEoCRIaChJWb3VjaGVyRXJyb3JTdHJLZXkYBCABKAliBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSDKError), ConfigDataSDKError.Parser, new string[3] { "ID", "StringError", "VoucherErrorStrKey" }, null, null, null)
		}));
	}
}
