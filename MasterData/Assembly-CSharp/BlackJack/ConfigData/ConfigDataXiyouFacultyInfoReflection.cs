using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouFacultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouFacultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhWGl5b3VGYWN1bHR5SW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i7gIKGkNvbmZpZ0RhdGFYaXlvdUZhY3VsdHlJbmZvEgoK\n            AklEGAIgASgFEh8KF1VubG9ja0ZhY3VsdHlUb3RhbExldmVsGAMgASgFEjgK\n            C1VubG9ja0NvbmRzGAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29u\n            ZGl0aW9uSW5mbxIxCglOZWVkSXRlbXMYBSADKAsyHi5CbGFja0phY2suQ29u\n            ZmlnRGF0YS5JdGVtSW5mbxI4CghGdW5jVHlwZRgGIAEoDjImLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLlhpeW91RmFjdWx0eVR5cGUSCgoCUDEYByABKAUSDAoE\n            SWNvbhgIIAEoCRIQCghJY29uR3JheRgJIAEoCRIPCgdHcm91cElkGAogASgF\n            EhcKD1VubG9ja1RpcFN0cktleRgLIAEoCRISCgpOYW1lU3RyS2V5GAwgASgJ\n            EhIKCkRlc2NTdHJLZXkYDSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouFacultyInfo), ConfigDataXiyouFacultyInfo.Parser, new string[12]
			{
				"ID", "UnlockFacultyTotalLevel", "UnlockConds", "NeedItems", "FuncType", "P1", "Icon", "IconGray", "GroupId", "UnlockTipStrKey",
				"NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
