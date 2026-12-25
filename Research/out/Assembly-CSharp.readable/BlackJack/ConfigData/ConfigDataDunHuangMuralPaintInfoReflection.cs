using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDunHuangMuralPaintInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDunHuangMuralPaintInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRHVuSHVhbmdNdXJhbFBhaW50SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8inwEKIENvbmZpZ0RhdGFEdW5IdWFuZ011cmFs\r\n            UGFpbnRJbmZvEgoKAklEGAIgASgFEkIKC1BhaW50VW5sb2NrGAMgAygLMi0u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuRHVuSHVhbmdQYWludFVubG9ja0luZm8S\r\n            FgoOTmVlZENvbG9ySW5mb3MYBCADKAUSEwoLUHJlZmFiTGFiZWwYBSABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangMuralPaintInfo), ConfigDataDunHuangMuralPaintInfo.Parser, new string[4] { "ID", "PaintUnlock", "NeedColorInfos", "PrefabLabel" }, null, null, null)
		}));
	}
}
