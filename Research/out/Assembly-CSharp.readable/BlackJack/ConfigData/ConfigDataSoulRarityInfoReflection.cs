using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulRarityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulRarityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhU291bFJhcml0eUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIvkBChhDb25maWdEYXRhU291bFJhcml0eUluZm8SCgoCSUQY\r\n            AiABKAUSLAoGUmFyaXR5GAMgASgOMhwuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            UmFyaXR5Eg0KBUNvdW50GAQgASgFEhIKCkxldmVsTGltaXQYBSABKAUSEAoI\r\n            U21lbHRFeHAYBiABKAUSFgoOU291bFBhcnRpY2xlSWQYByABKAUSGQoRU291\r\n            bFBhcnRpY2xlQ291bnQYCCABKAUSDgoGUmVzdWx0GAkgASgFEhIKCk1lbHRl\r\n            ZEl0ZW0YCiABKAUSFwoPTWVsdGVkSXRlbVF1YW50GAsgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulRarityInfo), ConfigDataSoulRarityInfo.Parser, new string[10] { "ID", "Rarity", "Count", "LevelLimit", "SmeltExp", "SoulParticleId", "SoulParticleCount", "Result", "MeltedItem", "MeltedItemQuant" }, null, null, null)
		}));
	}
}
