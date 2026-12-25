using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenMissionRefinerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenMissionRefinerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU291U2hlbk1pc3Npb25SZWZpbmVySW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8itwEKI0NvbmZpZ0RhdGFTb3VTaGVuTWlz\r\n            c2lvblJlZmluZXJJbmZvEgoKAklEGAIgASgFEhEKCU5QQ0NoYXJJZBgDIAEo\r\n            BRIZChFEZWZhdWx0QWN0aW9uTGlzdBgEIAMoCRITCgtVbmxvY2tDb25kcxgF\r\n            IAMoBRISCgpEaWFsb2d1ZUlkGAYgASgFEhIKCk5hbWVTdHJLZXkYByABKAkS\r\n            GQoRRGVzY3JpcHRpb25TdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenMissionRefinerInfo), ConfigDataSouShenMissionRefinerInfo.Parser, new string[7] { "ID", "NPCCharId", "DefaultActionList", "UnlockConds", "DialogueId", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
