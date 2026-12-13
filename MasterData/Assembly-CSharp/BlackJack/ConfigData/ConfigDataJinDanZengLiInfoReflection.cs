using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataJinDanZengLiInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataJinDanZengLiInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhSmluRGFuWmVuZ0xpSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8itAEKGkNvbmZpZ0RhdGFKaW5EYW5aZW5nTGlJbmZvEgoK\n            AklEGAIgASgFEhkKEVJlbGF0ZWRBY3Rpdml0eUlkGAMgASgFEhEKCU1pc3Np\n            b25JZBgEIAEoBRIyCglBY3RvclNpZ24YBSABKA4yHy5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5BY3RvclNpZ24SEQoJSGVhZEltYWdlGAYgASgJEhUKDUNvbnRl\n            bnRTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataJinDanZengLiInfo), ConfigDataJinDanZengLiInfo.Parser, new string[6] { "ID", "RelatedActivityId", "MissionId", "ActorSign", "HeadImage", "ContentStrKey" }, null, null, null)
		}));
	}
}
