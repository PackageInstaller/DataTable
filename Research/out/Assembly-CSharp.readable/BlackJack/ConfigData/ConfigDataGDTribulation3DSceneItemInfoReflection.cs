using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulation3DSceneItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulation3DSceneItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhR0RUcmlidWxhdGlvbjNEU2NlbmVJdGVtSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iygIKJkNvbmZpZ0RhdGFHRFRyaWJ1\r\n            bGF0aW9uM0RTY2VuZUl0ZW1JbmZvEgoKAklEGAIgASgFEhAKCFJvb3ROYW1l\r\n            GAMgASgJEhAKCExldmVsSWRzGAQgAygFEg8KB0dyb3VwSWQYBSABKAUSNwoK\r\n            VW5sb2NrQ29uZBgGIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRp\r\n            dGlvbkluZm8SOQoMQ29tcGxldGVDb25kGAcgAygLMiMuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxJCChVOZXh0TGV2ZWxDb21wZWxldENv\r\n            bmQYCCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZv\r\n            EhIKCk5hbWVTdHJLZXkYCSABKAkSEwoLRGVzYzFTdHJLZXkYCiABKAliBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulation3DSceneItemInfo), ConfigDataGDTribulation3DSceneItemInfo.Parser, new string[9] { "ID", "RootName", "LevelIds", "GroupId", "UnlockCond", "CompleteCond", "NextLevelCompeletCond", "NameStrKey", "Desc1StrKey" }, null, null, null)
		}));
	}
}
