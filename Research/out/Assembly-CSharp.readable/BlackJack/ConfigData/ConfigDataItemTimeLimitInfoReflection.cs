using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataItemTimeLimitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataItemTimeLimitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhSXRlbVRpbWVMaW1pdEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIv0BChtDb25maWdEYXRhSXRlbVRpbWVMaW1pdEluZm8S\r\n            CgoCSUQYAiABKAUSFAoMT3ZlcnRpbWVEYXRlGAMgASgJEhMKC1JlY3ljbGVS\r\n            YXRlGAQgASgFEkMKE1JlY3ljbGVFeGNoYW5nZUluZm8YBSADKAsyJi5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5JdGVtRXhjaGFuZ2VJbmZvEhcKD0l0ZW1SZWN5\r\n            Y2xlTWFpbBgGIAEoBRIXCg9FeHBpcmVkV2FybmluZzEYByABKAUSFwoPRXhw\r\n            aXJlZFdhcm5pbmcyGAggASgFEhcKD0V4cGlyZWRXYXJuaW5nMxgJIAEoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataItemTimeLimitInfo), ConfigDataItemTimeLimitInfo.Parser, new string[8] { "ID", "OvertimeDate", "RecycleRate", "RecycleExchangeInfo", "ItemRecycleMail", "ExpiredWarning1", "ExpiredWarning2", "ExpiredWarning3" }, null, null, null)
		}));
	}
}
