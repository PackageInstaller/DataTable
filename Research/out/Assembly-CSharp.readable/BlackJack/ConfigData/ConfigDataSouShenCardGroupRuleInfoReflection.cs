using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardGroupRuleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardGroupRuleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhU291U2hlbkNhcmRHcm91cFJ1bGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byK6AQoiQ29uZmlnRGF0YVNvdVNoZW5DYXJk\r\n            R3JvdXBSdWxlSW5mbxIKCgJJRBgCIAEoBRI3CghDYXJkVHlwZRgDIAEoDjIl\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlNvdVNoZW5DYXJkVHlwZRIbChNUeXBl\r\n            TWF4Q291bnRJbkdyb3VwGAQgASgFEh0KFVNpbmdsZU1heENvdW50SW5Hcm91\r\n            cBgFIAEoBRITCgtPd25NYXhMaW1pdBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardGroupRuleInfo), ConfigDataSouShenCardGroupRuleInfo.Parser, new string[5] { "ID", "CardType", "TypeMaxCountInGroup", "SingleMaxCountInGroup", "OwnMaxLimit" }, null, null, null)
		}));
	}
}
