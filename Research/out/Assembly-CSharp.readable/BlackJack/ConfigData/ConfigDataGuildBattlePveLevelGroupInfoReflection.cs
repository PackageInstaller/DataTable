using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildBattlePveLevelGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildBattlePveLevelGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhR3VpbGRCYXR0bGVQdmVMZXZlbEdyb3VwSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ilQEKJkNvbmZpZ0RhdGFHdWlsZEJh\r\n            dHRsZVB2ZUxldmVsR3JvdXBJbmZvEgoKAklEGAIgASgFEhEKCUxpYnJhcnlJ\r\n            RBgDIAEoBRIxCglMZXZlbExpc3QYBCADKAsyHi5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5MZXZlbDJJRBIZChFQdmVIZXJvUmFuZG9tTGlzdBgFIAMoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildBattlePveLevelGroupInfo), ConfigDataGuildBattlePveLevelGroupInfo.Parser, new string[4] { "ID", "LibraryID", "LevelList", "PveHeroRandomList" }, null, null, null)
		}));
	}
}
