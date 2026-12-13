using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowHeadlinesItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowHeadlinesItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQmFja0Zsb3dIZWFkbGluZXNJdGVtSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i0QMKI0NvbmZpZ0RhdGFCYWNrRmxvd0hl\n            YWRsaW5lc0l0ZW1JbmZvEgoKAklEGAIgASgFEg8KB0Rpc2FibGUYAyABKAgS\n            DgoGSXNNYWluGAQgASgIEhAKCFByaW9yaXR5GAUgASgFEkAKEEdhbWVGdW5j\n            dGlvblR5cGUYBiABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5HYW1lRnVu\n            Y3Rpb25UeXBlEkUKGE9wZXJhdGlvbmFsQWN0aXZpdHlQYXJtcxgHIAMoCzIj\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkFjdGl2aXR5UGFyYW0SQwoWQ29uZGl0\n            aW9uc0ZvclJlY29tbWVuZBgIIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkNvbmRpdGlvbkluZm8SPgoRQ29uZGl0aW9uc0Zvck9wZW4YCSADKAsyIy5C\n            bGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEg4KBlJld2FyZBgK\n            IAEoBRIPCgdCR0ltYWdlGAsgASgJEhEKCURyb3BJdGVtcxgMIAMoBRIUCgxQ\n            bGF5VGl0bGVLZXkYDSABKAkSEwoLUGxheURlc2NLZXkYDiABKAliBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowHeadlinesItemInfo), ConfigDataBackFlowHeadlinesItemInfo.Parser, new string[13]
			{
				"ID", "Disable", "IsMain", "Priority", "GameFunctionType", "OperationalActivityParms", "ConditionsForRecommend", "ConditionsForOpen", "Reward", "BGImage",
				"DropItems", "PlayTitleKey", "PlayDescKey"
			}, null, null, null)
		}));
	}
}
