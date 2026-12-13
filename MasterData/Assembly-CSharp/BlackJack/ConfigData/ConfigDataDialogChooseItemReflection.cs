using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDialogChooseItemReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDialogChooseItemReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhRGlhbG9nQ2hvb3NlSXRlbS5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8igAEKGkNvbmZpZ0RhdGFEaWFsb2dDaG9vc2VJdGVtEgoK\n            AklEGAIgASgFEhQKDElzRmlyZURpYWxvZxgDIAEoCBIQCghEaWFsb2dJZBgE\n            IAEoBRIZChFTY2VuZUFjdGlvbklkTGlzdBgFIAMoBRITCgtXb3Jkc1N0cktl\n            eRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDialogChooseItem), ConfigDataDialogChooseItem.Parser, new string[5] { "ID", "IsFireDialog", "DialogId", "SceneActionIdList", "WordsStrKey" }, null, null, null)
		}));
	}
}
