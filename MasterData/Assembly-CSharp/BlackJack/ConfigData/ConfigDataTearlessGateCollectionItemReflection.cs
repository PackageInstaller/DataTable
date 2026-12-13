using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateCollectionItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateCollectionItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGVhcmxlc3NHYXRlQ29sbGVjdGlvbkl0ZW0ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvImoKJENvbmZpZ0RhdGFUZWFybGVzc0dh\r\n            dGVDb2xsZWN0aW9uSXRlbRIKCgJJRBgCIAEoBRIMCgRJY29uGAMgASgJEhQK\r\n            DEdldENvbmRpdGlvbhgEIAEoBRISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateCollectionItem), ConfigDataTearlessGateCollectionItem.Parser, new string[4] { "ID", "Icon", "GetCondition", "DescStrKey" }, null, null, null)
		}));
	}
}
