using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowCardPoolGiftItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowCardPoolGiftItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhQmFja0Zsb3dDYXJkUG9vbEdpZnRJdGVtSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ipQEKJkNvbmZpZ0RhdGFCYWNrRmxv\r\n            d0NhcmRQb29sR2lmdEl0ZW1JbmZvEgoKAklEGAIgASgFEhEKCUxpbWl0RGF5\r\n            cxgDIAEoBRIUCgxEdXJhdGlvbkRheXMYBCABKAUSFgoORGFpbHlGcmVlVGlt\r\n            ZXMYBSABKAUSFgoOSXNTaW5nbGVTZWxlY3QYBiABKAgSFgoOQ2FyZFBvb2xJ\r\n            ZExpc3QYByADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowCardPoolGiftItemInfo), ConfigDataBackFlowCardPoolGiftItemInfo.Parser, new string[6] { "ID", "LimitDays", "DurationDays", "DailyFreeTimes", "IsSingleSelect", "CardPoolIdList" }, null, null, null)
		}));
	}
}
