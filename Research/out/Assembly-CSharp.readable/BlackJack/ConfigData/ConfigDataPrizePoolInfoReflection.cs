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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhUHJpemVQb29sSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8izgEKF0NvbmZpZ0RhdGFQcml6ZVBvb2xJbmZvEgoKAklEGAIg\r\n            ASgFEhgKEFByaXplUG9vbEdyb3VwSWQYAyABKAUSFwoPTmV4dFByaXplUG9v\r\n            bElkGAQgASgFEhUKDUlzVW5saW1pdFBvb2wYBSABKAgSFwoPU3RhcnRUaW1l\r\n            T2Zmc2V0GAYgASgFEhUKDUVuZFRpbWVPZmZzZXQYByABKAUSFwoPR3JhbmRQ\r\n            cml6ZUNvdW50GAggASgFEhQKDFJlbWFya1N0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPrizePoolInfo), ConfigDataPrizePoolInfo.Parser, new string[8] { "ID", "PrizePoolGroupId", "NextPrizePoolId", "IsUnlimitPool", "StartTimeOffset", "EndTimeOffset", "GrandPrizeCount", "RemarkStrKey" }, null, null, null)
		}));
	}
}
