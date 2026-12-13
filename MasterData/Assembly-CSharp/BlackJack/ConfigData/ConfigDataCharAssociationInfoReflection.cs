using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharAssociationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharAssociationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQ2hhckFzc29jaWF0aW9uSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iSQodQ29uZmlnRGF0YUNoYXJBc3NvY2lhdGlvbklu\r\n            Zm8SCgoCSUQYAiABKAUSDQoFQ2hhckEYAyABKAUSDQoFQ2hhckIYBCABKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharAssociationInfo), ConfigDataCharAssociationInfo.Parser, new string[3] { "ID", "CharA", "CharB" }, null, null, null)
		}));
	}
}
