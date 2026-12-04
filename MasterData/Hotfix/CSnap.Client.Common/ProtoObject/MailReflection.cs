using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class MailReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MailReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFvYmplY3QvbWFpbC5wcm90bxIMcHJvdG9fb2JqZWN0IugECghNYWlsSW5m" + "bxIMCgRjb2RlGAEgASgNEhEKCXNlbmRlclVpZBgCIAEoBBISCgpzZW5kZXJO" + "YW1lGAMgASgJEg0KBXRpdGxlGAQgASgJEg8KB2NvbnRlbnQYBSABKAkSDwoH" + "Y3JlYXRlZBgGIAEoAxITCgtlZmZlY3RpdmVUbRgHIAEoAxITCgt0aXRsZVBh" + "cmFtcxgIIAMoCRIVCg1jb250ZW50UGFyYW1zGAkgAygJEhEKCXNob3dMZXZl" + "bBgKIAEoBRJIChFtdWx0aWxpbmd1YWxUaXRsZRgLIAMoCzItLnByb3RvX29i" + "amVjdC5NYWlsSW5mby5NdWx0aWxpbmd1YWxUaXRsZUVudHJ5EkwKE211bHRp" + "bGluZ3VhbENvbnRlbnQYDCADKAsyLy5wcm90b19vYmplY3QuTWFpbEluZm8u" + "TXVsdGlsaW5ndWFsQ29udGVudEVudHJ5EkYKEG11bHRpbGluZ3VhbFNpZ24Y" + "DSADKAsyLC5wcm90b19vYmplY3QuTWFpbEluZm8uTXVsdGlsaW5ndWFsU2ln" + "bkVudHJ5EhMKC2Nhcm91c2VsX2lkGA4gASgFGjgKFk11bHRpbGluZ3VhbFRp" + "dGxlRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgJOgI4ARo6ChhN" + "dWx0aWxpbmd1YWxDb250ZW50RW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVl" + "GAIgASgJOgI4ARo3ChVNdWx0aWxpbmd1YWxTaWduRW50cnkSCwoDa2V5GAEg" + "ASgJEg0KBXZhbHVlGAIgASgJOgI4ASLxAQoOTWFpbEF0dGFjaG1lbnQSNAoE" + "ZGF0YRgBIAMoCzImLnByb3RvX29iamVjdC5NYWlsQXR0YWNobWVudC5EYXRh" + "RW50cnkSNgoFZXh0cmEYAiADKAsyJy5wcm90b19vYmplY3QuTWFpbEF0dGFj" + "aG1lbnQuRXh0cmFFbnRyeRIWCg5hdHRhY2hlZE1haWxJZBgDIAEoBRorCglE" + "YXRhRW50cnkSCwoDa2V5GAEgASgNEg0KBXZhbHVlGAIgASgNOgI4ARosCgpF" + "eHRyYUVudHJ5EgsKA2tleRgBIAEoDRINCgV2YWx1ZRgCIAEoDToCOAEiNgoP" + "TWFpbEV4cGlyZWRJbmZvEhAKCGR1cmF0aW9uGAEgASgDEhEKCUV4cGlyZWRU" + "bRgCIAEoAyKUAgoKTWFpbERldGFpbBIOCgZtYWlsSWQYASABKAQSJAoEaW5m" + "bxgCIAEoCzIWLnByb3RvX29iamVjdC5NYWlsSW5mbxIpCgNhdHQYAyABKAsy" + "HC5wcm90b19vYmplY3QuTWFpbEF0dGFjaG1lbnQSEQoJZXhwaXJlZFRtGAQg" + "ASgDEg4KBmlzUmVhZBgFIAEoCBIUCgxhdHRhY2hTdGF0dXMYBiABKA0SEQoJ" + "aXNDb2xsZWN0GAcgASgIEhAKCGNhdGVnb3J5GAggASgFEhAKCGRlc3RVc2Vy" + "GAogASgEEjUKDWNvbnRlbnRfcGFyYW0YCyABKAsyHi5wcm90b19vYmplY3Qu" + "TWFpbENvbnRlbnRQYXJhbSLFAQobTWFpbENvbnRlbnRJdGVtRXhwaXJlZFBh" + "cmFtEg8KB2l0ZW1faWQYASABKAUSEgoKaXRlbV9jb3VudBgCIAEoBRJOCgt0" + "cmFuc19pdGVtcxgDIAMoCzI5LnByb3RvX29iamVjdC5NYWlsQ29udGVudEl0" + "ZW1FeHBpcmVkUGFyYW0uVHJhbnNJdGVtc0VudHJ5GjEKD1RyYW5zSXRlbXNF" + "bnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBInwKEE1haWxD" + "b250ZW50UGFyYW0SGgoSY29udGVudF9wYXJhbV90eXBlGAEgASgFEjwKCWl0" + "ZW1fbGlzdBgCIAMoCzIpLnByb3RvX29iamVjdC5NYWlsQ29udGVudEl0ZW1F" + "eHBpcmVkUGFyYW0SDgoGY2ZnX2lkGAMgASgFIp4DCglNYWlsQnJpZWYSDgoG" + "bWFpbElkGAEgASgEEiQKBGluZm8YAiABKAsyFi5wcm90b19vYmplY3QuTWFp" + "bEluZm8SKQoDYXR0GAMgASgLMhwucHJvdG9fb2JqZWN0Lk1haWxBdHRhY2ht" + "ZW50EjcKCHJlY2VpdmVyGAUgAygLMiUucHJvdG9fb2JqZWN0Lk1haWxCcmll" + "Zi5SZWNlaXZlckVudHJ5EhYKDmF0dGFjaFNob3dPbmx5GAYgASgIEhAKCGNh" + "dGVnb3J5GAcgASgFEhcKD3JlY2VpdmVDaGFubmVscxgIIAMoCRIZChFyZWdp" + "c3RlclRpbWVMaW1pdBgJIAMoAxISCgpsZXZlbExpbWl0GAogAygFEg4KBmdt" + "T3BJZBgLIAEoBBIXCg9yZWNlaXZlZF9kdXJpbmcYDiABKAUSEwoLYWN0aXZl" + "X3RpbWUYDyABKAMSFgoOZ21fZGVsZXRlX3RpbWUYECABKAMaLwoNUmVjZWl2" + "ZXJFbnRyeRILCgNrZXkYASABKA0SDQoFdmFsdWUYAiABKAg6AjgBIrQDCgdN" + "YWlsQm94EkEKDnN5c3RlbU1haWxEYXRhGAEgAygLMikucHJvdG9fb2JqZWN0" + "Lk1haWxCb3guU3lzdGVtTWFpbERhdGFFbnRyeRI/Cg11bmlvbk1haWxEYXRh" + "GAIgAygLMigucHJvdG9fb2JqZWN0Lk1haWxCb3guVW5pb25NYWlsRGF0YUVu" + "dHJ5Eg0KBW9wc2VxGAMgASgEEj8KDXJlY2VudENvbnRhY3QYBCADKAsyKC5w" + "cm90b19vYmplY3QuTWFpbEJveC5SZWNlbnRDb250YWN0RW50cnkaTwoTU3lz" + "dGVtTWFpbERhdGFFbnRyeRILCgNrZXkYASABKAQSJwoFdmFsdWUYAiABKAsy" + "GC5wcm90b19vYmplY3QuTWFpbERldGFpbDoCOAEaTgoSVW5pb25NYWlsRGF0" + "YUVudHJ5EgsKA2tleRgBIAEoBBInCgV2YWx1ZRgCIAEoCzIYLnByb3RvX29i" + "amVjdC5NYWlsRGV0YWlsOgI4ARo0ChJSZWNlbnRDb250YWN0RW50cnkSCwoD" + "a2V5GAEgASgEEg0KBXZhbHVlGAIgASgDOgI4ASJ+CgdNYWlsU2V0Ei0KBGRh" + "dGEYASADKAsyHy5wcm90b19vYmplY3QuTWFpbFNldC5EYXRhRW50cnkaRAoJ" + "RGF0YUVudHJ5EgsKA2tleRgBIAEoBBImCgV2YWx1ZRgCIAEoCzIXLnByb3Rv" + "X29iamVjdC5NYWlsQnJpZWY6AjgBIkkKCk1haWxHbG9iYWwSFAoMdWlkR2Vu" + "ZXJhdG9yGAEgASgEEiUKBmdsb2JhbBgCIAEoCzIVLnByb3RvX29iamVjdC5N" + "YWlsU2V0IoEBChZVc2VyUmVxR2xvYmFsTWFpbFBhcmFtEhAKCGxhc3RTeW5j" + "GAEgASgDEhMKC3VzZXJDaGFubmVsGAIgASgJEhQKDHJlZ2lzdGVyVGltZRgD" + "IAEoAxINCgVsZXZlbBgEIAEoBRIbChNsYXN0U3luY0RlbE1haWxUaW1lGAUg" + "ASgDKk4KDU1BSUxfQ0FURUdPUlkSDAoITV9DX05PTkUQABITCg9NX0NfU1lT" + "VEVNX1NlbGYQARILCgdNX0NfQm94EAISDQoJTV9DX1VOSU9OEAMqaQoUTWFp" + "bENvbnRlbnRQYXJhbVR5cGUSDgoKTV9DX1BfTk9ORRAAEhUKEU1fQ19QX0l0" + "ZW1FeHBpcmVkEAESEgoOTV9DX1BfQWN0aXZpdHkQAhIWChJNX0NfUF9Mb3R0" + "ZXJ5VGFibGUQA0IXWhVweC9wcm90by9wcm90b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
		{
			typeof(MAIL_CATEGORY),
			typeof(MailContentParamType)
		}, new GeneratedClrTypeInfo[11]
		{
			new GeneratedClrTypeInfo(typeof(MailInfo), MailInfo.Parser, new string[14]
			{
				"Code", "SenderUid", "SenderName", "Title", "Content", "Created", "EffectiveTm", "TitleParams", "ContentParams", "ShowLevel",
				"MultilingualTitle", "MultilingualContent", "MultilingualSign", "CarouselId"
			}, null, null, new GeneratedClrTypeInfo[3]),
			new GeneratedClrTypeInfo(typeof(MailAttachment), MailAttachment.Parser, new string[3] { "Data", "Extra", "AttachedMailId" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(MailExpiredInfo), MailExpiredInfo.Parser, new string[2] { "Duration", "ExpiredTm" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailDetail), MailDetail.Parser, new string[10] { "MailId", "Info", "Att", "ExpiredTm", "IsRead", "AttachStatus", "IsCollect", "Category", "DestUser", "ContentParam" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailContentItemExpiredParam), MailContentItemExpiredParam.Parser, new string[3] { "ItemId", "ItemCount", "TransItems" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(MailContentParam), MailContentParam.Parser, new string[3] { "ContentParamType", "ItemList", "CfgId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailBrief), MailBrief.Parser, new string[13]
			{
				"MailId", "Info", "Att", "Receiver", "AttachShowOnly", "Category", "ReceiveChannels", "RegisterTimeLimit", "LevelLimit", "GmOpId",
				"ReceivedDuring", "ActiveTime", "GmDeleteTime"
			}, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(MailBox), MailBox.Parser, new string[4] { "SystemMailData", "UnionMailData", "Opseq", "RecentContact" }, null, null, new GeneratedClrTypeInfo[3]),
			new GeneratedClrTypeInfo(typeof(MailSet), MailSet.Parser, new string[1] { "Data" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(MailGlobal), MailGlobal.Parser, new string[2] { "UidGenerator", "Global" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserReqGlobalMailParam), UserReqGlobalMailParam.Parser, new string[5] { "LastSync", "UserChannel", "RegisterTime", "Level", "LastSyncDelMailTime" }, null, null, null)
		}));
	}
}
