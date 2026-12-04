using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class MediaSubscribeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MediaSubscribeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch1tZXNzYWdlL21lZGlhX3N1YnNjcmliZS5wcm90bxILcHJvdG9fY3Ntc2ca" + "GG1lc3NhZ2UvZXJyb3JfY29kZS5wcm90byKcAQoaU0NfTm90aWZ5QWxsTWVk" + "aWFTdWJzY3JpYmUSSwoKbWVkaWFJZE1hcBgBIAMoCzI3LnByb3RvX2NzbXNn" + "LlNDX05vdGlmeUFsbE1lZGlhU3Vic2NyaWJlLk1lZGlhSWRNYXBFbnRyeRox" + "Cg9NZWRpYUlkTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgF" + "OgI4ASInChlDU19Db21wbGV0ZU1lZGlhU3Vic2NyaWJlEgoKAmlkGAEgASgF" + "IjoKGVNDX0NvbXBsZXRlTWVkaWFTdWJzY3JpYmUSEQoJZXJyb3JDb2RlGAEg" + "ASgFEgoKAmlkGAIgASgFIigKGkNTX0dldE1lZGlhU3Vic2NyaWJlUmV3YXJk" + "EgoKAmlkGAEgASgFIjsKGlNDX0dldE1lZGlhU3Vic2NyaWJlUmV3YXJkEhEK" + "CWVycm9yQ29kZRgBIAEoBRIKCgJpZBgCIAEoBUIWWhRweC9wcm90by9wcm90" + "b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ErrorCodeReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllMediaSubscribe), SC_NotifyAllMediaSubscribe.Parser, new string[1] { "MediaIdMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_CompleteMediaSubscribe), CS_CompleteMediaSubscribe.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CompleteMediaSubscribe), SC_CompleteMediaSubscribe.Parser, new string[2] { "ErrorCode", "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetMediaSubscribeReward), CS_GetMediaSubscribeReward.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetMediaSubscribeReward), SC_GetMediaSubscribeReward.Parser, new string[2] { "ErrorCode", "Id" }, null, null, null)
		}));
	}
}
