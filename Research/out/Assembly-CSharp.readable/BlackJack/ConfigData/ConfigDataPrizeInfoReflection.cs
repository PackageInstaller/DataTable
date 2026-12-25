using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPrizeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPrizeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlDb25maWdEYXRhUHJpemVJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\r\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\r\n            cm90byLUAQoTQ29uZmlnRGF0YVByaXplSW5mbxIKCgJJRBgCIAEoBRITCgtQ\r\n            cml6ZVBvb2xJZBgDIAEoBRIxCglQcml6ZUl0ZW0YBCADKAsyHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxIVCg1Qcml6ZUl0ZW1Db3V0GAUgASgF\r\n            EhQKDElzR3JhbmRQcml6ZRgGIAEoCBIUCgxJc1NjZW5kUHJpemUYByABKAgS\r\n            FgoOQWNjU2VsZWN0VGltZXMYCCABKAUSDgoGV2VpZ2h0GAkgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPrizeInfo), ConfigDataPrizeInfo.Parser, new string[8] { "ID", "PrizePoolId", "PrizeItem", "PrizeItemCout", "IsGrandPrize", "IsScendPrize", "AccSelectTimes", "Weight" }, null, null, null)
		}));
	}
}
