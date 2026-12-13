using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPrizePoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPrizePoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhUHJpemVQb29sSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8izgEKF0NvbmZpZ0RhdGFQcml6ZVBvb2xJbmZvEgoKAklEGAIg\n            ASgFEhgKEFByaXplUG9vbEdyb3VwSWQYAyABKAUSFwoPTmV4dFByaXplUG9v\n            bElkGAQgASgFEhUKDUlzVW5saW1pdFBvb2wYBSABKAgSFwoPU3RhcnRUaW1l\n            T2Zmc2V0GAYgASgFEhUKDUVuZFRpbWVPZmZzZXQYByABKAUSFwoPR3JhbmRQ\n            cml6ZUNvdW50GAggASgFEhQKDFJlbWFya1N0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPrizePoolInfo), ConfigDataPrizePoolInfo.Parser, new string[8] { "ID", "PrizePoolGroupId", "NextPrizePoolId", "IsUnlimitPool", "StartTimeOffset", "EndTimeOffset", "GrandPrizeCount", "RemarkStrKey" }, null, null, null)
		}));
	}
}
