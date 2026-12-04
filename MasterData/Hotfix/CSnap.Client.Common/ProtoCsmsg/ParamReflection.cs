using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ParamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ParamReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNtZXNzYWdlL3BhcmFtLnByb3RvEgtwcm90b19jc21zZxoSb2JqZWN0L3Bh" + "cmFtLnByb3RvImQKDlNDX1BhcmFtTm90aWZ5Eg8KB3BhcmFtSWQYASABKAUS" + "EgoKcGFyYW1WYWx1ZRgCIAEoAxItCgZvcmlnaW4YAyABKAsyHS5wcm90b19v" + "YmplY3QuVXNlclBhcmFtT3JpZ2luIkEKF1NDX1BhcmFtTG9naW5EYXRhTm90" + "aWZ5EiYKBXBhcmFtGAEgASgLMhcucHJvdG9fb2JqZWN0LlVzZXJQYXJhbSIN" + "CgtDU19QYXJhbUdldCKsAQoLU0NfUGFyYW1HZXQSRgoPcGFyYW1XaXRoT3Jp" + "Z2luGAEgAygLMi0ucHJvdG9fY3Ntc2cuU0NfUGFyYW1HZXQuUGFyYW1XaXRo" + "T3JpZ2luRW50cnkaVQoUUGFyYW1XaXRoT3JpZ2luRW50cnkSCwoDa2V5GAEg" + "ASgFEiwKBXZhbHVlGAIgASgLMh0ucHJvdG9fb2JqZWN0LlVzZXJQYXJhbU9y" + "aWdpbjoCOAFCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.ParamReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(SC_ParamNotify), SC_ParamNotify.Parser, new string[3] { "ParamId", "ParamValue", "Origin" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ParamLoginDataNotify), SC_ParamLoginDataNotify.Parser, new string[1] { "Param" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ParamGet), CS_ParamGet.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ParamGet), SC_ParamGet.Parser, new string[1] { "ParamWithOrigin" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
