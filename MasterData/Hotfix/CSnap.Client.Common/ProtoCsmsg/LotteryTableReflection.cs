using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class LotteryTableReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LotteryTableReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChttZXNzYWdlL2xvdHRlcnlfdGFibGUucHJvdG8SC3Byb3RvX2NzbXNnGhpv" + "YmplY3QvbG90dGVyeV90YWJsZS5wcm90byL1AgoYU0NfTm90aWZ5QWxsTG90" + "dGVyeVRhYmxlEhgKEGNsb3NlVGFibGVJZExpc3QYASADKAUSTQoMaW5kZXhM" + "aXN0TWFwGAIgAygLMjcucHJvdG9fY3Ntc2cuU0NfTm90aWZ5QWxsTG90dGVy" + "eVRhYmxlLkluZGV4TGlzdE1hcEVudHJ5EkUKCGdyb3VwTWFwGAQgAygLMjMu" + "cHJvdG9fY3Ntc2cuU0NfTm90aWZ5QWxsTG90dGVyeVRhYmxlLkdyb3VwTWFw" + "RW50cnkaUwoRSW5kZXhMaXN0TWFwRW50cnkSCwoDa2V5GAEgASgFEi0KBXZh" + "bHVlGAIgASgLMh4ucHJvdG9fb2JqZWN0LlVzZXJMb3R0ZXJ5VGFibGU6AjgB" + "GlQKDUdyb3VwTWFwRW50cnkSCwoDa2V5GAEgASgFEjIKBXZhbHVlGAIgASgL" + "MiMucHJvdG9fb2JqZWN0LlVzZXJMb3R0ZXJ5VGFibGVHcm91cDoCOAEiKAoV" + "U0NfTm90aWZ5TG90dGVyeVRhYmxlEg8KB3RhYmxlSWQYASADKAUiOQoTQ1Nf" + "RHJhd0xvdHRlcnlUYWJsZRIPCgd0YWJsZUlkGAEgASgFEhEKCWlzVGVuRHJh" + "dxgCIAEoCCJMChNTQ19EcmF3TG90dGVyeVRhYmxlEhEKCWVycm9yQ29kZRgB" + "IAEoBRIPCgd0YWJsZUlkGAIgASgFEhEKCWluZGV4TGlzdBgDIAMoBSI4ChRT" + "Q19DbG9zZUxvdHRlcnlUYWJsZRIPCgd0YWJsZUlkGAEgASgFEg8KB2lzQ2xv" + "c2UYAiABKAgiJwoUQ1NfUmVzZXRMb3R0ZXJ5VGFibGUSDwoHdGFibGVJZBgB" + "IAEoBSI6ChRTQ19SZXNldExvdHRlcnlUYWJsZRIRCgllcnJvckNvZGUYASAB" + "KAUSDwoHdGFibGVJZBgCIAEoBSImChNDU19PcGVuTG90dGVyeVRhYmxlEg8K" + "B2dyb3VwSWQYASABKAUiqQEKE1NDX09wZW5Mb3R0ZXJ5VGFibGUSEQoJZXJy" + "b3JDb2RlGAEgASgFEg8KB2dyb3VwSWQYAiABKAUSPgoHaXRlbU1hcBgDIAMo" + "CzItLnByb3RvX2NzbXNnLlNDX09wZW5Mb3R0ZXJ5VGFibGUuSXRlbU1hcEVu" + "dHJ5Gi4KDEl0ZW1NYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiAB" + "KAM6AjgBIi8KHENTX0NvbGxlY3RMb3R0ZXJ5VGFibGVSZXdhcmQSDwoHdGFi" + "bGVJZBgBIAEoBSJCChxTQ19Db2xsZWN0TG90dGVyeVRhYmxlUmV3YXJkEhEK" + "CWVycm9yQ29kZRgBIAEoBRIPCgd0YWJsZUlkGAIgASgFIkgKHUNTX1Byb2dy" + "ZXNzTG90dGVyeVRhYmxlUmV3YXJkEg8KB3RhYmxlSWQYASABKAUSFgoOcHJv" + "Z3Jlc3NJZExpc3QYAiADKAUi1QEKHVNDX1Byb2dyZXNzTG90dGVyeVRhYmxl" + "UmV3YXJkEhEKCWVycm9yQ29kZRgBIAEoBRIPCgd0YWJsZUlkGAIgASgFEhYK" + "DnByb2dyZXNzSWRMaXN0GAMgAygFEkgKB2l0ZW1NYXAYBCADKAsyNy5wcm90" + "b19jc21zZy5TQ19Qcm9ncmVzc0xvdHRlcnlUYWJsZVJld2FyZC5JdGVtTWFw" + "RW50cnkaLgoMSXRlbU1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgC" + "IAEoAzoCOAFCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.LotteryTableReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllLotteryTable), SC_NotifyAllLotteryTable.Parser, new string[3] { "CloseTableIdList", "IndexListMap", "GroupMap" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyLotteryTable), SC_NotifyLotteryTable.Parser, new string[1] { "TableId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DrawLotteryTable), CS_DrawLotteryTable.Parser, new string[2] { "TableId", "IsTenDraw" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DrawLotteryTable), SC_DrawLotteryTable.Parser, new string[3] { "ErrorCode", "TableId", "IndexList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CloseLotteryTable), SC_CloseLotteryTable.Parser, new string[2] { "TableId", "IsClose" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ResetLotteryTable), CS_ResetLotteryTable.Parser, new string[1] { "TableId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ResetLotteryTable), SC_ResetLotteryTable.Parser, new string[2] { "ErrorCode", "TableId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_OpenLotteryTable), CS_OpenLotteryTable.Parser, new string[1] { "GroupId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_OpenLotteryTable), SC_OpenLotteryTable.Parser, new string[3] { "ErrorCode", "GroupId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_CollectLotteryTableReward), CS_CollectLotteryTableReward.Parser, new string[1] { "TableId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CollectLotteryTableReward), SC_CollectLotteryTableReward.Parser, new string[2] { "ErrorCode", "TableId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ProgressLotteryTableReward), CS_ProgressLotteryTableReward.Parser, new string[2] { "TableId", "ProgressIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ProgressLotteryTableReward), SC_ProgressLotteryTableReward.Parser, new string[4] { "ErrorCode", "TableId", "ProgressIdList", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
