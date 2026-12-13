using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataVoteEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataVoteEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhVm90ZUVudHJ5SW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8ixAEKF0NvbmZpZ0RhdGFWb3RlRW50cnlJbmZvEgoKAklEGAIg\n            ASgFEhEKCVN0YXJ0VGltZRgDIAEoCRITCgtWb3RlRW5kVGltZRgEIAEoCRIP\n            CgdFbmRUaW1lGAUgASgJEhIKClZvdGVJdGVtSWQYBiABKAUSEwoLSW5pdFZv\n            dGVOdW0YByABKAUSEQoJVm90ZUxldmVsGAggASgFEhMKC1ZvdGVJdGVtSWRz\n            GAkgAygFEhMKC0Rlc2NyaXB0aW9uGAogASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataVoteEntryInfo), ConfigDataVoteEntryInfo.Parser, new string[9] { "ID", "StartTime", "VoteEndTime", "EndTime", "VoteItemId", "InitVoteNum", "VoteLevel", "VoteItemIds", "Description" }, null, null, null)
		}));
	}
}
