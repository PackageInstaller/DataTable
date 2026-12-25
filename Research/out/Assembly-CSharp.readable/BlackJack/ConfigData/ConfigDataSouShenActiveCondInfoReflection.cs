using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenActiveCondInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenActiveCondInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU291U2hlbkFjdGl2ZUNvbmRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKWAQofQ29uZmlnRGF0YVNvdVNoZW5BY3RpdmVD\r\n            b25kSW5mbxIKCgJJRBgCIAEoBRJDCg5BY3RpdmVDb25kVHlwZRgDIAEoDjIr\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNvdVNoZW5BY3RpdmVDb25kVHlwZRIK\r\n            CgJQMRgEIAEoBRIKCgJQMhgFIAEoBRIKCgJQMxgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenActiveCondInfo), ConfigDataSouShenActiveCondInfo.Parser, new string[5] { "ID", "ActiveCondType", "P1", "P2", "P3" }, null, null, null)
		}));
	}
}
