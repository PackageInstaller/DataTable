using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class RankReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RankReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL3JhbmsucHJvdG8SC3Byb3RvX2NzbXNnGhFvYmplY3QvcmFu" + "ay5wcm90byI6CgpDU19HZXRSYW5rEhAKCHJhbmtUeXBlGAEgASgFEg0KBXN0" + "YXJ0GAIgASgFEgsKA2VuZBgDIAEoBSKmAQoKU0NfR2V0UmFuaxIQCghyYW5r" + "VHlwZRgBIAEoBRINCgVzdGFydBgCIAEoBRILCgNlbmQYAyABKAUSKAoIcmFu" + "a0RhdGEYBCADKAsyFi5wcm90b19vYmplY3QuUmFua0RhdGESLAoMc2VsZlJh" + "bmtEYXRhGAUgASgLMhYucHJvdG9fb2JqZWN0LlJhbmtEYXRhEhIKCnRvdGFs" + "Q291bnQYBiABKAUiQQoRQ1NfR2V0SGlzdG9yeVJhbmsSEAoIcmFua1R5cGUY" + "ASABKAUSDQoFc3RhcnQYAiABKAUSCwoDZW5kGAMgASgFIpkBChFTQ19HZXRI" + "aXN0b3J5UmFuaxIQCghyYW5rVHlwZRgBIAEoBRINCgVzdGFydBgCIAEoBRIL" + "CgNlbmQYAyABKAUSKAoIcmFua0RhdGEYBCADKAsyFi5wcm90b19vYmplY3Qu" + "UmFua0RhdGESLAoMc2VsZlJhbmtEYXRhGAUgASgLMhYucHJvdG9fb2JqZWN0" + "LlJhbmtEYXRhQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.RankReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(CS_GetRank), CS_GetRank.Parser, new string[3] { "RankType", "Start", "End" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetRank), SC_GetRank.Parser, new string[6] { "RankType", "Start", "End", "RankData", "SelfRankData", "TotalCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetHistoryRank), CS_GetHistoryRank.Parser, new string[3] { "RankType", "Start", "End" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetHistoryRank), SC_GetHistoryRank.Parser, new string[5] { "RankType", "Start", "End", "RankData", "SelfRankData" }, null, null, null)
		}));
	}
}
