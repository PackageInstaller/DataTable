using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStarCrystalReforgeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStarCrystalReforgeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU3RhckNyeXN0YWxSZWZvcmdlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ivAEKIENvbmZpZ0RhdGFTdGFyQ3J5c3RhbFJl\r\n            Zm9yZ2VJbmZvEgoKAklEGAIgASgFEkYKDFJlZm9yZ2VJbmZvcxgDIAMoCzIw\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLlN0YXJDcnlzdGFsUmVmb3JnZUxpbmtJ\r\n            bmZvEhUKDUNvbnN1bWVJdGVtSUQYBCABKAUSFgoOQ29uc3VtZUl0ZW1OdW0Y\r\n            BSABKAUSFQoNU3VwcG9ydExldmVscxgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStarCrystalReforgeInfo), ConfigDataStarCrystalReforgeInfo.Parser, new string[5] { "ID", "ReforgeInfos", "ConsumeItemID", "ConsumeItemNum", "SupportLevels" }, null, null, null)
		}));
	}
}
