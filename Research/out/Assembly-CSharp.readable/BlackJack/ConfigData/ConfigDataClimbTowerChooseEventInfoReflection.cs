using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerChooseEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerChooseEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2xpbWJUb3dlckNob29zZUV2ZW50SW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i9QEKI0NvbmZpZ0RhdGFDbGltYlRvd2Vy\r\n            Q2hvb3NlRXZlbnRJbmZvEgoKAklEGAIgASgFEhgKEENob29zZUVmZmVjdExp\r\n            c3QYAyADKAUSEwoLQ2hvb3NlU3BpbmUYBCABKAUSDAoESWNvbhgFIAEoCRIT\r\n            CgtUaXRsZVN0cktleRgGIAEoCRIZChFEZXNjcmlwdGlvblN0cktleRgHIAEo\r\n            CRIbChNDaG9vc2VTdHJpbmcxU3RyS2V5GAggASgJEhsKE0Nob29zZVN0cmlu\r\n            ZzJTdHJLZXkYCSABKAkSGwoTQ2hvb3NlU3RyaW5nM1N0cktleRgKIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerChooseEventInfo), ConfigDataClimbTowerChooseEventInfo.Parser, new string[9] { "ID", "ChooseEffectList", "ChooseSpine", "Icon", "TitleStrKey", "DescriptionStrKey", "ChooseString1StrKey", "ChooseString2StrKey", "ChooseString3StrKey" }, null, null, null)
		}));
	}
}
