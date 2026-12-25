using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenTrainingMoraleMultipleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenTrainingMoraleMultipleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhRmVuZ1NoZW5UcmFpbmluZ01vcmFsZU11bHRpcGxlSW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ieQosQ29uZmlnRGF0YUZl\r\n            bmdTaGVuVHJhaW5pbmdNb3JhbGVNdWx0aXBsZUluZm8SCgoCSUQYAiABKAUS\r\n            FAoMTGVmdEVuZFBvaW50GAMgASgFEhUKDVJpZ2h0RW5kUG9pbnQYBCABKAUS\r\n            EAoITXVsdGlwbGUYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenTrainingMoraleMultipleInfo), ConfigDataFengShenTrainingMoraleMultipleInfo.Parser, new string[4] { "ID", "LeftEndPoint", "RightEndPoint", "Multiple" }, null, null, null)
		}));
	}
}
