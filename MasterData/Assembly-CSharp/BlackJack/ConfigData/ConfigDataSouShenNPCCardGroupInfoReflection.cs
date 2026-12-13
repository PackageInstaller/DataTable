using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenNPCCardGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenNPCCardGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU291U2hlbk5QQ0NhcmRHcm91cEluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIqcBCiFDb25maWdEYXRhU291U2hlbk5QQ0Nh\r\n            cmRHcm91cEluZm8SCgoCSUQYAiABKAUSRAoRT3JpZ2luYWxDYXJkc0luZm8Y\r\n            AyADKAsyKS5CbGFja0phY2suQ29uZmlnRGF0YS5OUENPcmlnaW5hbENhcmRJ\r\n            bmZvEhUKDUNoYXJDYXJkc0luZm8YBCADKAUSGQoRRml4ZWRDYXJkU2VxdWVu\r\n            Y2UYBSADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenNPCCardGroupInfo), ConfigDataSouShenNPCCardGroupInfo.Parser, new string[4] { "ID", "OriginalCardsInfo", "CharCardsInfo", "FixedCardSequence" }, null, null, null)
		}));
	}
}
