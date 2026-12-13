using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectOrganSurgeryCategoryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectOrganSurgeryCategoryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjVDb25maWdEYXRhU2VsZkJ1aWxkU2VjdE9yZ2FuU3VyZ2VyeUNhdGVnb3J5\n            SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVE\n            ZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iXwovQ29uZmlnRGF0\n            YVNlbGZCdWlsZFNlY3RPcmdhblN1cmdlcnlDYXRlZ29yeUluZm8SCgoCSUQY\n            AiABKAUSDAoEU29ydBgDIAEoBRISCgpOYW1lU3RyS2V5GAQgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectOrganSurgeryCategoryInfo), ConfigDataSelfBuildSectOrganSurgeryCategoryInfo.Parser, new string[3] { "ID", "Sort", "NameStrKey" }, null, null, null)
		}));
	}
}
