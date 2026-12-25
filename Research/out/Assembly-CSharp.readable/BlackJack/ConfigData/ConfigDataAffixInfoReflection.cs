using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAffixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAffixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDb25maWdEYXRhQWZmaXhJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\r\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\r\n            cm90byK6AgoTQ29uZmlnRGF0YUFmZml4SW5mbxIKCgJJRBgCIAEoBRItCgRU\r\n            eXBlGAMgASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWZmaXhUeXBlEjkK\r\n            CkVmZmVjdFR5cGUYBCABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5BZmZp\r\n            eEVmZmVjdFR5cGUSPQoMRWZmZWN0VGFyZ2V0GAUgASgOMicuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQWZmaXhFZmZlY3RUYXJnZXQSEQoJUGFyYW1MaXN0GAYg\r\n            AygFEgwKBEljb24YByABKAkSFAoMU2VsZWN0ZWRJY29uGAggASgJEg8KB1Zp\r\n            c2libGUYCSABKAgSEgoKTmFtZVN0cktleRgKIAEoCRISCgpEZXNjU3RyS2V5\r\n            GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAffixInfo), ConfigDataAffixInfo.Parser, new string[10] { "ID", "Type", "EffectType", "EffectTarget", "ParamList", "Icon", "SelectedIcon", "Visible", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
