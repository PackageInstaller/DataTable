using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class VoteReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static VoteReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpWb3RlLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byJGChBQcm9Wb3RlRW50cnlJbmZvEgoKAklkGAEg\r\n            ASgFEhQKDEhhc1ZvdGVQb2ludBgCIAEoCBIQCghWb3RlVGltZRgDIAEoBSIe\r\n            ChBWb3RlR2V0VGlja2V0UmVxEgoKAklkGAIgASgFIi4KEFZvdGVHZXRUaWNr\r\n            ZXRBY2sSDgoGUmVzdWx0GAEgASgFEgoKAklkGAIgASgFIqcBCg1Wb3RlRG9P\r\n            bmNlUmVxEgoKAklkGAIgASgFElQKDVZvdGVJdGVtSW5mb3MYAyADKAsyPS5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuVm90ZURvT25jZVJlcS5Wb3Rl\r\n            SXRlbUluZm9zRW50cnkaNAoSVm90ZUl0ZW1JbmZvc0VudHJ5EgsKA2tleRgB\r\n            IAEoBRINCgV2YWx1ZRgCIAEoBToCOAEitwEKDVZvdGVEb09uY2VBY2sSDgoG\r\n            UmVzdWx0GAEgASgFEgoKAklkGAIgASgFElQKDVZvdGVJdGVtSW5mb3MYAyAD\r\n            KAsyPS5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuVm90ZURvT25jZUFj\r\n            ay5Wb3RlSXRlbUluZm9zRW50cnkaNAoSVm90ZUl0ZW1JbmZvc0VudHJ5EgsK\r\n            A2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiIAoSVm90ZVF1ZXJ5UmVz\r\n            dWx0UmVxEgoKAklkGAIgASgFInQKElZvdGVRdWVyeVJlc3VsdEFjaxIOCgZS\r\n            ZXN1bHQYASABKAUSCgoCSWQYAiABKAUSQgoKUmVzdWx0SW5mbxgDIAEoCzIu\r\n            LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9Wb3RlUmVzdWx0SW5m\r\n            byKbAQoRUHJvVm90ZVJlc3VsdEluZm8SSAoFVGlvbnMYASADKAsyOS5CbGFj\r\n            a0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvVm90ZVJlc3VsdEluZm8uVGlv\r\n            bnNFbnRyeRIOCgZWb3RlSWQYAiABKAUaLAoKVGlvbnNFbnRyeRILCgNrZXkY\r\n            ASABKAUSDQoFdmFsdWUYAiABKAU6AjgBYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(ProVoteEntryInfo), ProVoteEntryInfo.Parser, new string[3] { "Id", "HasVotePoint", "VoteTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoteGetTicketReq), VoteGetTicketReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoteGetTicketAck), VoteGetTicketAck.Parser, new string[2] { "Result", "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoteDoOnceReq), VoteDoOnceReq.Parser, new string[2] { "Id", "VoteItemInfos" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(VoteDoOnceAck), VoteDoOnceAck.Parser, new string[3] { "Result", "Id", "VoteItemInfos" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(VoteQueryResultReq), VoteQueryResultReq.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VoteQueryResultAck), VoteQueryResultAck.Parser, new string[3] { "Result", "Id", "ResultInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProVoteResultInfo), ProVoteResultInfo.Parser, new string[2] { "Tions", "VoteId" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
