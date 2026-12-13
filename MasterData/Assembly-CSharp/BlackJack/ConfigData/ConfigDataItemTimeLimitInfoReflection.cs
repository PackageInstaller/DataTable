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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSXRlbVRpbWVMaW1pdEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIv0BChtDb25maWdEYXRhSXRlbVRpbWVMaW1pdEluZm8S\n            CgoCSUQYAiABKAUSFAoMT3ZlcnRpbWVEYXRlGAMgASgJEhMKC1JlY3ljbGVS\n            YXRlGAQgASgFEkMKE1JlY3ljbGVFeGNoYW5nZUluZm8YBSADKAsyJi5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5JdGVtRXhjaGFuZ2VJbmZvEhcKD0l0ZW1SZWN5\n            Y2xlTWFpbBgGIAEoBRIXCg9FeHBpcmVkV2FybmluZzEYByABKAUSFwoPRXhw\n            aXJlZFdhcm5pbmcyGAggASgFEhcKD0V4cGlyZWRXYXJuaW5nMxgJIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataItemTimeLimitInfo), ConfigDataItemTimeLimitInfo.Parser, new string[8] { "ID", "OvertimeDate", "RecycleRate", "RecycleExchangeInfo", "ItemRecycleMail", "ExpiredWarning1", "ExpiredWarning2", "ExpiredWarning3" }, null, null, null)
		}));
	}
}
