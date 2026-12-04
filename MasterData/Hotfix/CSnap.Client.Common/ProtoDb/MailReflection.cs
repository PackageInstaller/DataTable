using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class MailReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MailReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9tYWlsLnByb3RvEghwcm90b19kYiIwCgpHbG9iYWxNYWlsEiIKBGRh" + "dGEYASABKAsyFC5wcm90b19kYi5NYWlsR2xvYmFsInEKCFVzZXJNYWlsEhoK" + "Emdsb2JhbE1haWxMYXN0U3luYxgBIAEoAxImCgVpbmZvcxgCIAMoCzIXLnBy" + "b3RvX2RiLk1haWxUb3RhbEluZm8SIQoZZ2xvYmFsX2RlbF9tYWlsX2xhc3Rf" + "c3luYxgEIAEoAyJbCg1NYWlsVG90YWxJbmZvEiQKBGJhc2UYASABKAsyFi5w" + "cm90b19kYi5NYWlsQmFzZUluZm8SJAoGZGV0YWlsGAIgASgLMhQucHJvdG9f" + "ZGIuTWFpbERldGFpbCLPAQoMTWFpbEJhc2VJbmZvEg4KBm1haWxJZBgBIAEo" + "BBIRCglleHBpcmVkVG0YBCABKAMSDgoGaXNSZWFkGAUgASgIEhQKDGF0dGFj" + "aFN0YXR1cxgGIAEoDRIRCglpc0NvbGxlY3QYByABKAgSEAoIY2F0ZWdvcnkY" + "CCABKAUSEAoIZGVzdFVzZXIYCiABKA0SEgoKZXhwaXJlVHlwZRgLIAEoBRIT" + "CgtleHBpcmVQYXJhbRgMIAEoAxIWCg5nbG9iYWxfbWFpbF9pZBgNIAEoBCKY" + "AQoKTWFpbERldGFpbBIOCgZtYWlsSWQYASABKAQSIAoEaW5mbxgCIAEoCzIS" + "LnByb3RvX2RiLk1haWxJbmZvEiUKA2F0dBgDIAEoCzIYLnByb3RvX2RiLk1h" + "aWxBdHRhY2htZW50EjEKDWNvbnRlbnRfcGFyYW0YBCABKAsyGi5wcm90b19k" + "Yi5NYWlsQ29udGVudFBhcmFtIi8KCk1haWxHbG9iYWwSIQoGZ2xvYmFsGAEg" + "ASgLMhEucHJvdG9fZGIuTWFpbFNldCLcBAoITWFpbEluZm8SDAoEY29kZRgB" + "IAEoDRIRCglzZW5kZXJVaWQYAiABKA0SEgoKc2VuZGVyTmFtZRgDIAEoCRIN" + "CgV0aXRsZRgEIAEoCRIPCgdjb250ZW50GAUgASgJEg8KB2NyZWF0ZWQYBiAB" + "KAMSEwoLZWZmZWN0aXZlVG0YByABKAMSEwoLdGl0bGVQYXJhbXMYCCADKAkS" + "FQoNY29udGVudFBhcmFtcxgJIAMoCRIRCglzaG93TGV2ZWwYCiABKAUSRAoR" + "bXVsdGlsaW5ndWFsVGl0bGUYCyADKAsyKS5wcm90b19kYi5NYWlsSW5mby5N" + "dWx0aWxpbmd1YWxUaXRsZUVudHJ5EkgKE211bHRpbGluZ3VhbENvbnRlbnQY" + "DCADKAsyKy5wcm90b19kYi5NYWlsSW5mby5NdWx0aWxpbmd1YWxDb250ZW50" + "RW50cnkSQgoQbXVsdGlsaW5ndWFsU2lnbhgNIAMoCzIoLnByb3RvX2RiLk1h" + "aWxJbmZvLk11bHRpbGluZ3VhbFNpZ25FbnRyeRITCgtjYXJvdXNlbF9pZBgO" + "IAEoBRo4ChZNdWx0aWxpbmd1YWxUaXRsZUVudHJ5EgsKA2tleRgBIAEoCRIN" + "CgV2YWx1ZRgCIAEoCToCOAEaOgoYTXVsdGlsaW5ndWFsQ29udGVudEVudHJ5" + "EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoCToCOAEaNwoVTXVsdGlsaW5n" + "dWFsU2lnbkVudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoCToCOAEi" + "/wEKDk1haWxBdHRhY2htZW50EjAKBGRhdGEYASADKAsyIi5wcm90b19kYi5N" + "YWlsQXR0YWNobWVudC5EYXRhRW50cnkSMgoFZXh0cmEYAiADKAsyIy5wcm90" + "b19kYi5NYWlsQXR0YWNobWVudC5FeHRyYUVudHJ5EhQKDGF0dGFjaFN0YXR1" + "cxgDIAEoDRIWCg5hdHRhY2hlZE1haWxJZBgEIAEoBRorCglEYXRhRW50cnkS" + "CwoDa2V5GAEgASgNEg0KBXZhbHVlGAIgASgNOgI4ARosCgpFeHRyYUVudHJ5" + "EgsKA2tleRgBIAEoDRINCgV2YWx1ZRgCIAEoDToCOAEidgoHTWFpbFNldBIp" + "CgRkYXRhGAEgAygLMhsucHJvdG9fZGIuTWFpbFNldC5EYXRhRW50cnkaQAoJ" + "RGF0YUVudHJ5EgsKA2tleRgBIAEoBBIiCgV2YWx1ZRgCIAEoCzITLnByb3Rv" + "X2RiLk1haWxCcmllZjoCOAEi9AMKCU1haWxCcmllZhIOCgZtYWlsSWQYASAB" + "KAQSIAoEaW5mbxgCIAEoCzISLnByb3RvX2RiLk1haWxJbmZvEiUKA2F0dBgD" + "IAEoCzIYLnByb3RvX2RiLk1haWxBdHRhY2htZW50EhAKCGNhdGVnb3J5GAQg" + "ASgFEjMKCHJlY2VpdmVyGAYgAygLMiEucHJvdG9fZGIuTWFpbEJyaWVmLlJl" + "Y2VpdmVyRW50cnkSQQoPcmVjZWl2ZUNoYW5uZWxzGAkgAygLMigucHJvdG9f" + "ZGIuTWFpbEJyaWVmLlJlY2VpdmVDaGFubmVsc0VudHJ5EhYKDmF0dGFjaFNo" + "b3dPbmx5GAogASgIEhIKCmxldmVsTGltaXQYCyADKAUSGQoRcmVnaXN0ZXJU" + "aW1lTGltaXQYDCADKAMSDgoGZ21PcElkGA0gASgEEhcKD3JlY2VpdmVkX2R1" + "cmluZxgOIAEoBRITCgthY3RpdmVfdGltZRgPIAEoAxIWCg5nbV9kZWxldGVf" + "dGltZRgQIAEoAxovCg1SZWNlaXZlckVudHJ5EgsKA2tleRgBIAEoDRINCgV2" + "YWx1ZRgCIAEoCDoCOAEaNgoUUmVjZWl2ZUNoYW5uZWxzRW50cnkSCwoDa2V5" + "GAEgASgJEg0KBXZhbHVlGAIgASgIOgI4ASLBAQobTWFpbENvbnRlbnRJdGVt" + "RXhwaXJlZFBhcmFtEg8KB2l0ZW1faWQYASABKAUSEgoKaXRlbV9jb3VudBgC" + "IAEoBRJKCgt0cmFuc19pdGVtcxgDIAMoCzI1LnByb3RvX2RiLk1haWxDb250" + "ZW50SXRlbUV4cGlyZWRQYXJhbS5UcmFuc0l0ZW1zRW50cnkaMQoPVHJhbnNJ" + "dGVtc0VudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEieAoQ" + "TWFpbENvbnRlbnRQYXJhbRIaChJjb250ZW50X3BhcmFtX3R5cGUYASABKAUS" + "OAoJaXRlbV9saXN0GAIgAygLMiUucHJvdG9fZGIuTWFpbENvbnRlbnRJdGVt" + "RXhwaXJlZFBhcmFtEg4KBmNmZ19pZBgDIAEoBUITWhFweC9wcm90by9wcm90" + "b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[12]
		{
			new GeneratedClrTypeInfo(typeof(GlobalMail), GlobalMail.Parser, new string[1] { "Data" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserMail), UserMail.Parser, new string[3] { "GlobalMailLastSync", "Infos", "GlobalDelMailLastSync" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailTotalInfo), MailTotalInfo.Parser, new string[2] { "Base", "Detail" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailBaseInfo), MailBaseInfo.Parser, new string[10] { "MailId", "ExpiredTm", "IsRead", "AttachStatus", "IsCollect", "Category", "DestUser", "ExpireType", "ExpireParam", "GlobalMailId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailDetail), MailDetail.Parser, new string[4] { "MailId", "Info", "Att", "ContentParam" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailGlobal), MailGlobal.Parser, new string[1] { "Global" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailInfo), MailInfo.Parser, new string[14]
			{
				"Code", "SenderUid", "SenderName", "Title", "Content", "Created", "EffectiveTm", "TitleParams", "ContentParams", "ShowLevel",
				"MultilingualTitle", "MultilingualContent", "MultilingualSign", "CarouselId"
			}, null, null, new GeneratedClrTypeInfo[3]),
			new GeneratedClrTypeInfo(typeof(MailAttachment), MailAttachment.Parser, new string[4] { "Data", "Extra", "AttachStatus", "AttachedMailId" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(MailSet), MailSet.Parser, new string[1] { "Data" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(MailBrief), MailBrief.Parser, new string[13]
			{
				"MailId", "Info", "Att", "Category", "Receiver", "ReceiveChannels", "AttachShowOnly", "LevelLimit", "RegisterTimeLimit", "GmOpId",
				"ReceivedDuring", "ActiveTime", "GmDeleteTime"
			}, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(MailContentItemExpiredParam), MailContentItemExpiredParam.Parser, new string[3] { "ItemId", "ItemCount", "TransItems" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(MailContentParam), MailContentParam.Parser, new string[3] { "ContentParamType", "ItemList", "CfgId" }, null, null, null)
		}));
	}
}
