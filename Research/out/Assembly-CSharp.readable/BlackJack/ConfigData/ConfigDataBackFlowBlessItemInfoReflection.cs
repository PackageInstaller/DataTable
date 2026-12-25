using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowBlessItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowBlessItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQmFja0Zsb3dCbGVzc0l0ZW1JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKFAQofQ29uZmlnRGF0YUJhY2tGbG93Qmxlc3NJ\r\n            dGVtSW5mbxIKCgJJRBgCIAEoBRI4CgtVbmxvY2tDb25kcxgDIAMoCzIjLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SEAoIRnVuQmxlc3MY\r\n            BCADKAUSCgoCQkcYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowBlessItemInfo), ConfigDataBackFlowBlessItemInfo.Parser, new string[4] { "ID", "UnlockConds", "FunBless", "BG" }, null, null, null)
		}));
	}
}
