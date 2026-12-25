using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class DunHuangMuralReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DunHuangMuralReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChNEdW5IdWFuZ011cmFsLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2waEkNvbW1vbkRlZmluZS5wcm90byKZAQoUUHJvRHVuSHVhbmdNdXJh\r\n            bEluZm8SFgoOVW5sb2NrZWRDb2xvcnMYASADKAUSUQoQUGFpbnRSZWdpb25J\r\n            bmZvcxgCIAMoCzI3LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9E\r\n            dW5IdWFuZ011cmFsUmVnaW9uSW5mbxIWCg5TaGFyZWRNdXJhbElkcxgDIAMo\r\n            BSKYAQoaUHJvRHVuSHVhbmdNdXJhbFJlZ2lvbkluZm8SEAoIUmVnaW9uSWQY\r\n            ASABKAUSFwoPU2VsZWN0ZWRDb2xvcklkGAIgASgFEk8KDEN1cnJlbnRDb2xv\r\n            chgDIAEoCzI5LkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9EdW5I\r\n            dWFuZ1BhaW50Q29sb3JSR0JJbmZvIk4KHFByb0R1bkh1YW5nUGFpbnRDb2xv\r\n            clJHQkluZm8SCgoCUDEYASABKAUSCgoCUDIYAiABKAUSCgoCUDMYAyABKAUS\r\n            CgoCUDQYBCABKAUihQEKH0R1bkh1YW5nTXVyYWxSZXBhaXJQYWludEluZm9S\r\n            ZXESDwoHUGFpbnRJZBgBIAEoBRJRChBQYWludFJlZ2lvbkluZm9zGAIgAygL\r\n            MjcuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0R1bkh1YW5nTXVy\r\n            YWxSZWdpb25JbmZvIpUBCh9EdW5IdWFuZ011cmFsUmVwYWlyUGFpbnRJbmZv\r\n            QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdQYWludElkGAIgASgFElEKEFBhaW50\r\n            UmVnaW9uSW5mb3MYAyADKAsyNy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9j\r\n            b2wuUHJvRHVuSHVhbmdNdXJhbFJlZ2lvbkluZm8iKAoVRHVuSHVhbmdNdXJh\r\n            bFNoYXJlUmVxEg8KB011cmFsSWQYASABKAUiOAoVRHVuSHVhbmdNdXJhbFNo\r\n            YXJlQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdNdXJhbElkGAIgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(ProDunHuangMuralInfo), ProDunHuangMuralInfo.Parser, new string[3] { "UnlockedColors", "PaintRegionInfos", "SharedMuralIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProDunHuangMuralRegionInfo), ProDunHuangMuralRegionInfo.Parser, new string[3] { "RegionId", "SelectedColorId", "CurrentColor" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProDunHuangPaintColorRGBInfo), ProDunHuangPaintColorRGBInfo.Parser, new string[4] { "P1", "P2", "P3", "P4" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DunHuangMuralRepairPaintInfoReq), DunHuangMuralRepairPaintInfoReq.Parser, new string[2] { "PaintId", "PaintRegionInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DunHuangMuralRepairPaintInfoAck), DunHuangMuralRepairPaintInfoAck.Parser, new string[3] { "Result", "PaintId", "PaintRegionInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DunHuangMuralShareReq), DunHuangMuralShareReq.Parser, new string[1] { "MuralId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DunHuangMuralShareAck), DunHuangMuralShareAck.Parser, new string[2] { "Result", "MuralId" }, null, null, null)
		}));
	}
}
