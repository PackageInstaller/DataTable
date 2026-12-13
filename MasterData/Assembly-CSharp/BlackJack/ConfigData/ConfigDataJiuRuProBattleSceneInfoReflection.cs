using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJiuRuProBattleSceneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJiuRuProBattleSceneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSml1UnVQcm9CYXR0bGVTY2VuZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvItwFCiFDb25maWdEYXRhSml1UnVQcm9CYXR0\r\n            bGVTY2VuZUluZm8SCgoCSUQYAiABKAUSDwoHR3JvdXBJZBgDIAEoBRI9ChBS\r\n            YW5kb21BcmVhUGFyYW0xGAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Q29uZkFjdG9yUG9zZRI9ChBSYW5kb21BcmVhUGFyYW0yGAUgAygLMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ29uZkFjdG9yUG9zZRI9ChBSYW5kb21BcmVh\r\n            UGFyYW0zGAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZkFjdG9y\r\n            UG9zZRI9ChBSYW5kb21BcmVhUGFyYW00GAcgAygLMiMuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuQ29uZkFjdG9yUG9zZRI9ChBSYW5kb21BcmVhUGFyYW01GAgg\r\n            AygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZkFjdG9yUG9zZRI9ChBS\r\n            YW5kb21BcmVhUGFyYW02GAkgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Q29uZkFjdG9yUG9zZRI+ChFSYW5kb21BcmVhRm9ySGVybxgKIAMoCzIjLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkNvbmZBY3RvclBvc2USQwoWUmFuZG9tQXJl\r\n            YUZvckZhY2lsaXRpZRgLIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNv\r\n            bmZBY3RvclBvc2USHwoXUmFuZG9tU3VtbW9uTm9ybWFsR3JvdXAYDCADKAUS\r\n            HQoVUmFuZG9tU3VtbW9uUmFyZUdyb3VwGA0gAygFEh0KFVJhbmRvbVN1bW1v\r\n            bkhlcm9Hcm91cBgOIAMoBRIiChpSYW5kb21TdW1tb25GYWNpbGl0aWVHcm91\r\n            cBgPIAMoBRIYChBHcm91cFJlZnJlc2hSdWxlGBAgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJiuRuProBattleSceneInfo), ConfigDataJiuRuProBattleSceneInfo.Parser, new string[15]
			{
				"ID", "GroupId", "RandomAreaParam1", "RandomAreaParam2", "RandomAreaParam3", "RandomAreaParam4", "RandomAreaParam5", "RandomAreaParam6", "RandomAreaForHero", "RandomAreaForFacilitie",
				"RandomSummonNormalGroup", "RandomSummonRareGroup", "RandomSummonHeroGroup", "RandomSummonFacilitieGroup", "GroupRefreshRule"
			}, null, null, null)
		}));
	}
}
