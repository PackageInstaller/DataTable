using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ULRBoxReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ULRBoxReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgxVTFJCb3gucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbBoS\r\n            Q29tbW9uRGVmaW5lLnByb3RvIkYKDVByb1VMUkJveEluZm8SDQoFQm94SWQY\r\n            ASABKAUSEgoKVW5sb2NrRGF0ZRgCIAEoAxISCgpVTFJWZXJzaW9uGAMgASgI\r\n            YgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ProULRBoxInfo), ProULRBoxInfo.Parser, new string[3] { "BoxId", "UnlockDate", "ULRVersion" }, null, null, null)
		}));
	}
}
