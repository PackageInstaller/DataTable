using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEnclosureBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEnclosureBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhRW5jbG9zdXJlQnVmSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i5wEKGkNvbmZpZ0RhdGFFbmNsb3N1cmVCdWZJbmZvEgoK\n            AklEGAIgASgFEhAKCFByaW9yaXR5GAMgASgFEhIKCkVsYXBzZVR1cm4YBCAB\n            KAUSEwoLQ2hhcmFjdGVySUQYBSABKAUSEAoIQnVmZkxpc3QYBiADKAUSMwoK\n            TGV2ZWxJbmZvcxgHIAMoCzIfLkJsYWNrSmFjay5Db25maWdEYXRhLkxldmVs\n            SW5mbxI7ChFCdWZmTGlzdFdoZW5MZWF2ZRgIIAMoCzIgLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkFkZEJ1ZkluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEnclosureBufInfo), ConfigDataEnclosureBufInfo.Parser, new string[7] { "ID", "Priority", "ElapseTurn", "CharacterID", "BuffList", "LevelInfos", "BuffListWhenLeave" }, null, null, null)
		}));
	}
}
