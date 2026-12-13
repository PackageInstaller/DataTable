using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataULRBoxInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataULRBoxInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChpDb25maWdEYXRhVUxSQm94SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\n            cHJvdG8i/AIKFENvbmZpZ0RhdGFVTFJCb3hJbmZvEgoKAklEGAIgASgFEj4K\n            EU5vcm1hbFVubG9ja0NvbmRzGAMgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuQ29uZGl0aW9uSW5mbxIYChBOb3JtYWxVbmxvY2tJdGVtGAQgASgFEhUK\n            DVVMUlVubG9ja0l0ZW0YBSABKAUSEgoKQm94U3RvcnlJZBgGIAEoBRIRCglC\n            b3hDYXJkSWQYByADKAUSFQoNQ0RQYWNrUmVzUGF0aBgIIAEoCRITCgtEaXNj\n            UmVzUGF0aBgJIAEoCRISCgpDRENvbnRlbnRzGAogAygFEhAKCE90aGVySWRz\n            GAsgAygFEhMKC1ByZXZpZXdDRElkGAwgASgFEhUKDVNob3dVbmxvY2tUaXAY\n            DSABKAUSEgoKTmFtZVN0cktleRgOIAEoCRIWCg5DRFRpdGxlMVN0cktleRgP\n            IAEoCRIWCg5DRFRpdGxlMlN0cktleRgQIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRBoxInfo), ConfigDataULRBoxInfo.Parser, new string[15]
			{
				"ID", "NormalUnlockConds", "NormalUnlockItem", "ULRUnlockItem", "BoxStoryId", "BoxCardId", "CDPackResPath", "DiscResPath", "CDContents", "OtherIds",
				"PreviewCDId", "ShowUnlockTip", "NameStrKey", "CDTitle1StrKey", "CDTitle2StrKey"
			}, null, null, null)
		}));
	}
}
