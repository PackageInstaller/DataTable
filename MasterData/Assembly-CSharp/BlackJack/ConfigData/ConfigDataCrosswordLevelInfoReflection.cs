using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCrosswordLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCrosswordLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQ3Jvc3N3b3JkTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byK8AQocQ29uZmlnRGF0YUNyb3Nzd29yZExldmVsSW5m\n            bxIKCgJJRBgCIAEoBRIPCgdTY2VuZUlkGAMgASgFEhoKEkZpcnN0RW5lcmd5\n            U3VjY2VzcxgEIAEoBRIRCglVbmxvY2tEYXkYBSABKAUSDQoFTWFwSWQYBiAB\n            KAUSQQoOVW5sb2NrV29yZExpc3QYByADKAsyKS5CbGFja0phY2suQ29uZmln\n            RGF0YS5Dcm9zc3dvcmRVbmxvY2tJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordLevelInfo), ConfigDataCrosswordLevelInfo.Parser, new string[6] { "ID", "SceneId", "FirstEnergySuccess", "UnlockDay", "MapId", "UnlockWordList" }, null, null, null)
		}));
	}
}
