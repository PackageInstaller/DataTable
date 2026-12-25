using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleMapResInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleMapResInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQmF0dGxlTWFwUmVzSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i2AMKGkNvbmZpZ0RhdGFCYXR0bGVNYXBSZXNJbmZvEgoK\r\n            AklEGAIgASgFEhMKC0JhdHRsZU1hcElkGAMgASgFEgsKA1JlcxgEIAEoCRJE\r\n            ChhBdHRhY2tUZWFtRm9ybWF0aW9uR3JpZHMYBSADKAsyIi5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5NYXBBY3RvclBvc2USRAoYRGVmZW5kVGVhbUZvcm1hdGlv\r\n            bkdyaWRzGAYgAygLMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTWFwQWN0b3JQ\r\n            b3NlEkUKGU5ldXRyYWxUZWFtRm9ybWF0aW9uR3JpZHMYByADKAsyIi5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5NYXBBY3RvclBvc2USRAoPU2NlbmVPYmplY3RM\r\n            aXN0GAggAygLMisuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0dGxlU2NlbmVP\r\n            YmplY3RJbmZvElQKE0ZhY2lsaXRlQWN0b3JTZXR1cHMYCSADKAsyNy5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5CYXR0bGVTY2VuZUZhY2lsaXRlQWN0b3JTZXR1\r\n            cEluZm8SHQoVQ2FtZXJhRGVmYXVsdFBvc2l0aW9uGAogAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleMapResInfo), ConfigDataBattleMapResInfo.Parser, new string[9] { "ID", "BattleMapId", "Res", "AttackTeamFormationGrids", "DefendTeamFormationGrids", "NeutralTeamFormationGrids", "SceneObjectList", "FaciliteActorSetups", "CameraDefaultPosition" }, null, null, null)
		}));
	}
}
