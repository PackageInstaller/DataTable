using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameActorInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameActorInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVBY3RvckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIv4BCiFDb25maWdEYXRhU2ltdWxhdGlvbkdh\r\n            bWVBY3RvckluZm8SCgoCSUQYAiABKAUSNwoLVW5sb2NrQ29uZHMYAyADKAsy\r\n            Ii5CbGFja0phY2suQ29uZmlnRGF0YS5TR1VuTG9ja0NvbmQSDgoGR2VuZGVy\r\n            GAQgASgFEj4KBFRhZ3MYBSADKA4yMC5CbGFja0phY2suQ29uZmlnRGF0YS5T\r\n            aW11bGF0aW9uR2FtZUFjdG9yVGFnVHlwZRINCgVCZWdpbhgGIAEoCBIOCgZD\r\n            aGFySWQYByABKAUSEQoJQ2hhcnZvaWNlGAggASgFEhIKCk5hbWVTdHJLZXkY\r\n            CSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameActorInfo), ConfigDataSimulationGameActorInfo.Parser, new string[8] { "ID", "UnlockConds", "Gender", "Tags", "Begin", "CharId", "Charvoice", "NameStrKey" }, null, null, null)
		}));
	}
}
