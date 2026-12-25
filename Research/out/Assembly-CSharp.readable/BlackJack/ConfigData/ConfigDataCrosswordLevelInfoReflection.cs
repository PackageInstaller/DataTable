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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQ3Jvc3N3b3JkTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byK8AQocQ29uZmlnRGF0YUNyb3Nzd29yZExldmVsSW5m\r\n            bxIKCgJJRBgCIAEoBRIPCgdTY2VuZUlkGAMgASgFEhoKEkZpcnN0RW5lcmd5\r\n            U3VjY2VzcxgEIAEoBRIRCglVbmxvY2tEYXkYBSABKAUSDQoFTWFwSWQYBiAB\r\n            KAUSQQoOVW5sb2NrV29yZExpc3QYByADKAsyKS5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Dcm9zc3dvcmRVbmxvY2tJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCrosswordLevelInfo), ConfigDataCrosswordLevelInfo.Parser, new string[6] { "ID", "SceneId", "FirstEnergySuccess", "UnlockDay", "MapId", "UnlockWordList" }, null, null, null)
		}));
	}
}
