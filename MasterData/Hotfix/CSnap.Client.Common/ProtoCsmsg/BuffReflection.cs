using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BuffReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BuffReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL2J1ZmYucHJvdG8SC3Byb3RvX2NzbXNnGhFvYmplY3QvYnVm" + "Zi5wcm90byI1ChBTQ19BbGxCdWZmTm90aWZ5EiEKBWJ1ZmZzGAEgAygLMhIu" + "cHJvdG9fb2JqZWN0LkJ1ZmYiPgoQQnVmZlVwZGF0ZVJlYXNvbhIYChB1c2VH" + "b2xkQm9vc3RDYXJkGAEgASgIEhAKCGJhdHRsZUlkGAIgASgFIsABChNTQ19V" + "cGRhdGVCdWZmTm90aWZ5EiYKCmFkZGVkQnVmZnMYASADKAsyEi5wcm90b19v" + "YmplY3QuQnVmZhIoCgxyZW1vdmVkQnVmZnMYAiADKAsyEi5wcm90b19vYmpl" + "Y3QuQnVmZhIoCgx1cGRhdGVkQnVmZnMYAyADKAsyEi5wcm90b19vYmplY3Qu" + "QnVmZhItCgZyZWFzb24YBCABKAsyHS5wcm90b19jc21zZy5CdWZmVXBkYXRl" + "UmVhc29uQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.BuffReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(SC_AllBuffNotify), SC_AllBuffNotify.Parser, new string[1] { "Buffs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BuffUpdateReason), BuffUpdateReason.Parser, new string[2] { "UseGoldBoostCard", "BattleId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateBuffNotify), SC_UpdateBuffNotify.Parser, new string[4] { "AddedBuffs", "RemovedBuffs", "UpdatedBuffs", "Reason" }, null, null, null)
		}));
	}
}
