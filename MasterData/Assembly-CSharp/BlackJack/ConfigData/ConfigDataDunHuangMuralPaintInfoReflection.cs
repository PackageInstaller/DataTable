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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhRHVuSHVhbmdNdXJhbFBhaW50SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8inwEKIENvbmZpZ0RhdGFEdW5IdWFuZ011cmFs\n            UGFpbnRJbmZvEgoKAklEGAIgASgFEkIKC1BhaW50VW5sb2NrGAMgAygLMi0u\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuRHVuSHVhbmdQYWludFVubG9ja0luZm8S\n            FgoOTmVlZENvbG9ySW5mb3MYBCADKAUSEwoLUHJlZmFiTGFiZWwYBSABKAli\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangMuralPaintInfo), ConfigDataDunHuangMuralPaintInfo.Parser, new string[4] { "ID", "PaintUnlock", "NeedColorInfos", "PrefabLabel" }, null, null, null)
		}));
	}
}
