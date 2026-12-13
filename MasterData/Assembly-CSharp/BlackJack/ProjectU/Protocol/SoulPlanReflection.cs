using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class SoulPlanReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SoulPlanReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5Tb3VsUGxhbi5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iVwoRU291bFBsYW5VcGRhdGVSZXESQgoM\r\n            U291bFBsYW5JbmZvGAEgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb1NvdWxQbGFuSW5mbyJnChFTb3VsUGxhblVwZGF0ZUFjaxIOCgZS\r\n            ZXN1bHQYASABKAUSQgoMU291bFBsYW5JbmZvGAIgASgLMiwuQmxhY2tKYWNr\r\n            LlByb2plY3RVLlByb3RvY29sLlByb1NvdWxQbGFuSW5mbyInChFTb3VsUGxh\r\n            blJlbW92ZVJlcRISCgpJbnN0YW5jZUlkGAEgASgFIjcKEVNvdWxQbGFuUmVt\r\n            b3ZlQWNrEg4KBlJlc3VsdBgBIAEoBRISCgpJbnN0YW5jZUlkGAIgASgFIjsK\r\n            FlNvdWxQbGFuU2V0VG9wU3RhdGVSZXESEgoKSW5zdGFuY2VJZBgBIAEoBRIN\r\n            CgVJc1RvcBgCIAEoCCJLChZTb3VsUGxhblNldFRvcFN0YXRlQWNrEg4KBlJl\r\n            c3VsdBgBIAEoBRISCgpJbnN0YW5jZUlkGAIgASgFEg0KBUlzVG9wGAMgASgI\r\n            IjYKEFNvdWxQbGFuQXBwbHlSZXESEgoKSW5zdGFuY2VJZBgBIAEoBRIOCgZD\r\n            aGFySWQYAiABKAUiRgoQU291bFBsYW5BcHBseUFjaxIOCgZSZXN1bHQYASAB\r\n            KAUSEgoKSW5zdGFuY2VJZBgCIAEoBRIOCgZDaGFySWQYAyABKAUiYgoUU291\r\n            bEZpbHRlclBsYW5BZGRSZXESSgoORmlsdGVyUGxhbkluZm8YASABKAsyMi5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvU291bEZpbHRlclBsYW5J\r\n            bmZvInIKFFNvdWxGaWx0ZXJQbGFuQWRkQWNrEg4KBlJlc3VsdBgBIAEoBRJK\r\n            Cg5GaWx0ZXJQbGFuSW5mbxgCIAEoCzIyLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9Tb3VsRmlsdGVyUGxhbkluZm8idAoXU291bEZpbHRlclBs\r\n            YW5VcGRhdGVSZXESDQoFSW5kZXgYASABKAUSSgoORmlsdGVyUGxhbkluZm8Y\r\n            AiABKAsyMi5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvU291bEZp\r\n            bHRlclBsYW5JbmZvIoQBChdTb3VsRmlsdGVyUGxhblVwZGF0ZUFjaxIOCgZS\r\n            ZXN1bHQYASABKAUSDQoFSW5kZXgYAiABKAUSSgoORmlsdGVyUGxhbkluZm8Y\r\n            AyABKAsyMi5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvU291bEZp\r\n            bHRlclBsYW5JbmZvIjkKF1NvdWxGaWx0ZXJQbGFuUmVuYW1lUmVxEg0KBUlu\r\n            ZGV4GAEgASgFEg8KB05ld05hbWUYAiABKAkiSQoXU291bEZpbHRlclBsYW5S\r\n            ZW5hbWVBY2sSDgoGUmVzdWx0GAEgASgFEg0KBUluZGV4GAIgASgFEg8KB05l\r\n            d05hbWUYAyABKAkiKAoXU291bEZpbHRlclBsYW5SZW1vdmVSZXESDQoFSW5k\r\n            ZXgYASABKAUiOAoXU291bEZpbHRlclBsYW5SZW1vdmVBY2sSDgoGUmVzdWx0\r\n            GAEgASgFEg0KBUluZGV4GAIgASgFIjAKF1NvdWxGaWx0ZXJQbGFuRXhwb3J0\r\n            UmVxEhUKDUV4cG9ydEluZGV4ZXMYASADKAUiPAoXU291bEZpbHRlclBsYW5F\r\n            eHBvcnRBY2sSDgoGUmVzdWx0GAEgASgFEhEKCUV4cG9ydEtleRgCIAEoCSI1\r\n            CiBTb3VsRmlsdGVyUGxhbkdldEV4cG9ydGVkSW5mb1JlcRIRCglFeHBvcnRL\r\n            ZXkYASABKAkiwwEKIFNvdWxGaWx0ZXJQbGFuR2V0RXhwb3J0ZWRJbmZvQWNr\r\n            Eg4KBlJlc3VsdBgBIAEoBRJCCgZTaGFyZXIYAiABKAsyMi5CbGFja0phY2su\r\n            UHJvamVjdFUuUHJvdG9jb2wuUHJvUGxheWVyU2ltcGxlc3RJbmZvEksKD0Zp\r\n            bHRlclBsYW5JbmZvcxgDIAMoCzIyLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9Tb3VsRmlsdGVyUGxhbkluZm8iZgoXU291bEZpbHRlclBsYW5J\r\n            bXBvcnRSZXESSwoPRmlsdGVyUGxhbkluZm9zGAEgAygLMjIuQmxhY2tKYWNr\r\n            LlByb2plY3RVLlByb3RvY29sLlByb1NvdWxGaWx0ZXJQbGFuSW5mbyJ2ChdT\r\n            b3VsRmlsdGVyUGxhbkltcG9ydEFjaxIOCgZSZXN1bHQYASABKAUSSwoPRmls\r\n            dGVyUGxhbkluZm9zGAIgAygLMjIuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb1NvdWxGaWx0ZXJQbGFuSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[22]
		{
			new GeneratedClrTypeInfo(typeof(SoulPlanUpdateReq), SoulPlanUpdateReq.Parser, new string[1] { "SoulPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanUpdateAck), SoulPlanUpdateAck.Parser, new string[2] { "Result", "SoulPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanRemoveReq), SoulPlanRemoveReq.Parser, new string[1] { "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanRemoveAck), SoulPlanRemoveAck.Parser, new string[2] { "Result", "InstanceId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanSetTopStateReq), SoulPlanSetTopStateReq.Parser, new string[2] { "InstanceId", "IsTop" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanSetTopStateAck), SoulPlanSetTopStateAck.Parser, new string[3] { "Result", "InstanceId", "IsTop" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanApplyReq), SoulPlanApplyReq.Parser, new string[2] { "InstanceId", "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulPlanApplyAck), SoulPlanApplyAck.Parser, new string[3] { "Result", "InstanceId", "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanAddReq), SoulFilterPlanAddReq.Parser, new string[1] { "FilterPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanAddAck), SoulFilterPlanAddAck.Parser, new string[2] { "Result", "FilterPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanUpdateReq), SoulFilterPlanUpdateReq.Parser, new string[2] { "Index", "FilterPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanUpdateAck), SoulFilterPlanUpdateAck.Parser, new string[3] { "Result", "Index", "FilterPlanInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanRenameReq), SoulFilterPlanRenameReq.Parser, new string[2] { "Index", "NewName" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanRenameAck), SoulFilterPlanRenameAck.Parser, new string[3] { "Result", "Index", "NewName" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanRemoveReq), SoulFilterPlanRemoveReq.Parser, new string[1] { "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanRemoveAck), SoulFilterPlanRemoveAck.Parser, new string[2] { "Result", "Index" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanExportReq), SoulFilterPlanExportReq.Parser, new string[1] { "ExportIndexes" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanExportAck), SoulFilterPlanExportAck.Parser, new string[2] { "Result", "ExportKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanGetExportedInfoReq), SoulFilterPlanGetExportedInfoReq.Parser, new string[1] { "ExportKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanGetExportedInfoAck), SoulFilterPlanGetExportedInfoAck.Parser, new string[3] { "Result", "Sharer", "FilterPlanInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanImportReq), SoulFilterPlanImportReq.Parser, new string[1] { "FilterPlanInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SoulFilterPlanImportAck), SoulFilterPlanImportAck.Parser, new string[2] { "Result", "FilterPlanInfos" }, null, null, null)
		}));
	}
}
