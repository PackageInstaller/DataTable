using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBaoQingTianMapTitleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBaoQingTianMapTitleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQmFvUWluZ1RpYW5NYXBUaXRsZS5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ijQEKHUNvbmZpZ0RhdGFCYW9RaW5nVGlhbk1hcFRp\r\n            dGxlEgoKAklEGAIgASgFEjcKClVubG9ja0NvbmQYAyADKAsyIy5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhIKCldvcmxkTWFwSWQYBCAB\r\n            KAUSEwoLVGl0bGVTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBaoQingTianMapTitle), ConfigDataBaoQingTianMapTitle.Parser, new string[4] { "ID", "UnlockCond", "WorldMapId", "TitleStrKey" }, null, null, null)
		}));
	}
}
