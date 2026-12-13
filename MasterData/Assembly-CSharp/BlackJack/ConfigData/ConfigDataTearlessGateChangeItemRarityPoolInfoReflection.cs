using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateChangeItemRarityPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateChangeItemRarityPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjRDb25maWdEYXRhVGVhcmxlc3NHYXRlQ2hhbmdlSXRlbVJhcml0eVBvb2xJ\r\n            bmZvLnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURl\r\n            ZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJqCi5Db25maWdEYXRh\r\n            VGVhcmxlc3NHYXRlQ2hhbmdlSXRlbVJhcml0eVBvb2xJbmZvEgoKAklEGAIg\r\n            ASgFEhYKDkZyb21JdGVtSWRMaXN0GAMgAygFEhQKDFRvSXRlbUlkTGlzdBgE\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateChangeItemRarityPoolInfo), ConfigDataTearlessGateChangeItemRarityPoolInfo.Parser, new string[3] { "ID", "FromItemIdList", "ToItemIdList" }, null, null, null)
		}));
	}
}
