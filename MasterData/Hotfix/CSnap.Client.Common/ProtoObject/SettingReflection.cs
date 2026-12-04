using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class SettingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SettingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRvYmplY3Qvc2V0dGluZy5wcm90bxIMcHJvdG9fb2JqZWN0KvkBCgxTRVRU" + "SU5HX1RZUEUSFQoRU0VUVElOR19QTEFZX01PREUQABIXChNTRVRUSU5HX01F" + "TUJFUl9NT0RFEAESFAoQU0VUVElOR19HVUlEQU5DRRACEhgKFFNFVFRJTkdf" + "Tk9WSUNFX0RSQU1BEAMSFwoTU0VUVElOR19HVUlERV9DT1VOVBAEEhYKElNF" + "VFRJTkdfTU9ERV9DT1VOVBAFEhkKFVNFVFRJTkdfUEFTU19HVUlEQU5DRRAG" + "EhgKFFNFVFRJTkdfVEVBTV9QVUJMSVNIEAcSIwofU0VUVElOR19OT1ZJQ0Vf" + "T1JfVkVURVJBTl9HVUlERRAIQhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIG" + "cHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(SETTING_TYPE) }, null));
	}
}
