using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneRefreshInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneRefreshInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQmF0dGxlU2NlbmVSZWZyZXNoSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i0AEKIENvbmZpZ0RhdGFCYXR0bGVTY2VuZVJl\r\n            ZnJlc2hJbmZvEgoKAklEGAIgASgFElQKE0ZhY2lsaXRlQWN0b3JTZXR1cHMY\r\n            AyADKAsyNy5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVTY2VuZUZhY2ls\r\n            aXRlQWN0b3JTZXR1cEluZm8SSgoOR3JpZEJ1ZmZTZXR1cHMYBCADKAsyMi5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVTY2VuZUdyaWRCdWZmU2V0dXBJ\r\n            bmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneRefreshInfo), ConfigDataBattleSceneRefreshInfo.Parser, new string[3] { "ID", "FaciliteActorSetups", "GridBuffSetups" }, null, null, null)
		}));
	}
}
