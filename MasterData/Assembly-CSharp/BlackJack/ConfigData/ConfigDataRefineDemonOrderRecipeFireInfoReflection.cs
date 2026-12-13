using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRefineDemonOrderRecipeFireInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRefineDemonOrderRecipeFireInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhUmVmaW5lRGVtb25PcmRlclJlY2lwZUZpcmVJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKiAQooQ29uZmlnRGF0YVJlZmlu\r\n            ZURlbW9uT3JkZXJSZWNpcGVGaXJlSW5mbxIKCgJJRBgCIAEoBRIVCg1NYXRl\r\n            cmlhbENvdW50GAMgASgFEhkKEUxvd0ZpcmVSZWZpbmVUaW1lGAQgAygFEhwK\r\n            FE1lZGl1bUZpcmVSZWZpbmVUaW1lGAUgAygFEhoKEkhpZ2hGaXJlUmVmaW5l\r\n            VGltZRgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRefineDemonOrderRecipeFireInfo), ConfigDataRefineDemonOrderRecipeFireInfo.Parser, new string[5] { "ID", "MaterialCount", "LowFireRefineTime", "MediumFireRefineTime", "HighFireRefineTime" }, null, null, null)
		}));
	}
}
