using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class LoginReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LoginReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNtZXNzYWdlL2xvZ2luLnByb3RvEgtwcm90b19jc21zZxoYb2JqZWN0L3Nl" + "cnZlcl9pbmZvLnByb3RvGhFvYmplY3QvdXNlci5wcm90byI0CgtDU19SZWdp" + "c3RlchIlCgVsb2dpbhgBIAEoCzIWLnByb3RvX2NzbXNnLkxvZ2luSW5mbyI2" + "CgtTQ19SZWdpc3RlchIRCgllcnJvckNvZGUYASABKAUSFAoMc2VydmVyT3Bl" + "blRzGAIgASgDIjEKCENTX0xvZ2luEiUKBWxvZ2luGAEgASgLMhYucHJvdG9f" + "Y3Ntc2cuTG9naW5JbmZvIrQCCghTQ19Mb2dpbhIKCgJpZBgBIAEoDRIQCghu" + "aWNrTmFtZRgCIAEoCRIRCglhY2NvdW50SWQYAyABKAkSEgoKY3JlYXRlVGlt" + "ZRgEIAEoAxI2Cg1zdGF0aXN0aWNEYXRhGAUgASgLMh8ucHJvdG9fb2JqZWN0" + "LlVzZXJTdGF0aXN0aWNEYXRhEiwKCnNlcnZlckluZm8YBiABKAsyGC5wcm90" + "b19vYmplY3QuU2VydmVySW5mbxIdChVkZWZhdWx0TmFtZU5lZWRNb2RpZnkY" + "ByABKAgSEQoJZXJyb3JDb2RlGAkgASgFEhkKEXRvZGF5X2ZpcnN0X2xvZ2lu" + "GAogASgIEhgKEHBhc3NEdW5nZW9uR3VpZGUYCyABKAgSFgoOb3BlbmVkUHVz" + "aE1zZ3MYDCADKAUiNAoLQ1NfRGV2TG9naW4SJQoFbG9naW4YASABKAsyFi5w" + "cm90b19jc21zZy5Mb2dpbkluZm8iNgoNQ1NfR3Vlc3NMb2dpbhIlCgVsb2dp" + "bhgBIAEoCzIWLnByb3RvX2NzbXNnLkxvZ2luSW5mbyLZAgoJTG9naW5JbmZv" + "EhIKCnBsYXRmb3JtSWQYAiABKAkSEAoIc2VydmVySWQYAyABKA0SDgoGb3Bl" + "bklEGAQgASgJEg0KBXRva2VuGAUgASgJEg4KBnN5c3RlbRgGIAEoCRIKCgJp" + "cBgHIAEoCRIOCgZkZXZpY2UYCCABKAkSDwoHY2hhbm5lbBgJIAEoCRISCgpk" + "aXN0aW5jdElkGAogASgJEhUKDWNsaWVudFZlcnNpb24YCyABKAMSEAoIZ2V0" + "dWlDaWQYDCABKAkSFAoMc3ViQ2hhbm5lbElkGA0gASgJEhEKCWNoYW5uZWxJ" + "ZBgOIAEoCRIMCgRtYWlsGA8gASgJEhEKCWRzVmVyc2lvbhgQIAEoBRIrCgpy" + "ZWdpb25JbmZvGBQgASgLMhcucHJvdG9fY3Ntc2cuUmVnaW9uSW5mbxIWCg5j" + "bGllbnRMYW5ndWFnZRgVIAEoCSKuAgoKUmVnaW9uSW5mbxIOCgZyZ0NvZGUY" + "ASABKAkSDQoFb3BfaWQYAiABKAkSDwoHb3BfbmFtZRgDIAEoCRIKCgJvcxgE" + "IAEoCRIKCgJpcBgFIAEoCRIRCglkZXZpY2VfaWQYBiABKAkSEwoLZGV2aWNl" + "X21vZGUYByABKAkSEwoLZGV2aWNlX3R5cGUYCCABKAkSEQoJYnVuZGxlX2lk" + "GAkgASgJEhcKD3N5c3RlbV9sYW5ndWFnZRgKIAEoCRIWCg5zeXN0ZW1fY291" + "bnRyeRgLIAEoCRIUCgxuZXR3b3JrX3R5cGUYDCABKAkSFQoNc2NyZWVuX2hl" + "aWdodBgNIAEoCRIUCgxzY3JlZW5fd2lkdGgYDiABKAkSFAoMbWFudWZhY3R1" + "cmVyGA8gASgJIiEKD0NTX0FjY291bnRDaGVjaxIOCgZvcGVuSWQYASABKAki" + "IgoPU0NfQWNjb3VudENoZWNrEg8KB2lzRXhpc3QYASABKAgiLwoMQ1NfR3Vl" + "c3RCaW5kEhEKCW5ld09wZW5JZBgBIAEoCRIMCgRtYWlsGAIgASgJIiEKDFND" + "X0d1ZXN0QmluZBIRCgllcnJvckNvZGUYASABKAUiRwoPU0NfVXJnZW50Tm90" + "aWNlEjQKEHVyZ2VudE5vdGljZUxpc3QYASADKAsyGi5wcm90b19vYmplY3Qu" + "VXJnZW50Tm90aWNlIhcKFVNDX05vdGlmeVVwZGF0ZU5vdGljZUIWWhRweC9w" + "cm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ServerInfoReflection.Descriptor,
			ProtoObject.UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[14]
		{
			new GeneratedClrTypeInfo(typeof(CS_Register), CS_Register.Parser, new string[1] { "Login" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Register), SC_Register.Parser, new string[2] { "ErrorCode", "ServerOpenTs" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_Login), CS_Login.Parser, new string[1] { "Login" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Login), SC_Login.Parser, new string[11]
			{
				"Id", "NickName", "AccountId", "CreateTime", "StatisticData", "ServerInfo", "DefaultNameNeedModify", "ErrorCode", "TodayFirstLogin", "PassDungeonGuide",
				"OpenedPushMsgs"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_DevLogin), CS_DevLogin.Parser, new string[1] { "Login" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GuessLogin), CS_GuessLogin.Parser, new string[1] { "Login" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LoginInfo), LoginInfo.Parser, new string[17]
			{
				"PlatformId", "ServerId", "OpenID", "Token", "System", "Ip", "Device", "Channel", "DistinctId", "ClientVersion",
				"GetuiCid", "SubChannelId", "ChannelId", "Mail", "DsVersion", "RegionInfo", "ClientLanguage"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(RegionInfo), RegionInfo.Parser, new string[15]
			{
				"RgCode", "OpId", "OpName", "Os", "Ip", "DeviceId", "DeviceMode", "DeviceType", "BundleId", "SystemLanguage",
				"SystemCountry", "NetworkType", "ScreenHeight", "ScreenWidth", "Manufacturer"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_AccountCheck), CS_AccountCheck.Parser, new string[1] { "OpenId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_AccountCheck), SC_AccountCheck.Parser, new string[1] { "IsExist" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GuestBind), CS_GuestBind.Parser, new string[2] { "NewOpenId", "Mail" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GuestBind), SC_GuestBind.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UrgentNotice), SC_UrgentNotice.Parser, new string[1] { "UrgentNoticeList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyUpdateNotice), SC_NotifyUpdateNotice.Parser, null, null, null, null)
		}));
	}
}
