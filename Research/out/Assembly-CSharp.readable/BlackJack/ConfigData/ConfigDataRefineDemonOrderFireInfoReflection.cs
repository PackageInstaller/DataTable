using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonOrderFireInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonOrderFireInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhUmVmaW5lRGVtb25PcmRlckZpcmVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKDAQoiQ29uZmlnRGF0YVJlZmluZURlbW9u\r\n            T3JkZXJGaXJlSW5mbxIKCgJJRBgCIAEoBRI9CglGaXJlTGV2ZWwYAyABKA4y\r\n            Ki5CbGFja0phY2suQ29uZmlnRGF0YS5SZWZpbmVEZW1vbkZpcmVMZXZlbBIS\r\n            CgpSZWZpbmVUaW1lGAQgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonOrderFireInfo), ConfigDataRefineDemonOrderFireInfo.Parser, new string[3] { "ID", "FireLevel", "RefineTime" }, null, null, null)
		}));
	}
}
