using System;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public static class SdkPayReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SdkPayReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChVtZXNzYWdlL3Nka19wYXkucHJvdG8SC3Byb3RvX2NzbXNnIiUKDkNTX1Nk" + "a1BheUNoZWNrEhMKC3JlY2hhcmdlX2lkGAEgASgFIjgKDlNDX1Nka1BheUNo" + "ZWNrEhMKC3JlY2hhcmdlX2lkGAEgASgFEhEKCWVycm9yQ29kZRgCIAEoBSKE" + "AgoSU0NfUmVjaGFyZ2VTdWNjZXNzEhMKC3JlY2hhcmdlX2lkGAEgASgFEhYK" + "DmZpcnN0X3JlY2hhcmdlGAIgASgIEhMKC3RyYW5zcGFyZW50GAMgASgJElIK" + "EmFkdmVydGlzaW5nX3BhcmFtcxgEIAMoCzI2LnByb3RvX2NzbXNnLlNDX1Jl" + "Y2hhcmdlU3VjY2Vzcy5BZHZlcnRpc2luZ1BhcmFtc0VudHJ5Eg4KBmFtb3Vu" + "dBgFIAEoBRIOCgZzb3VyY2UYBiABKAUaOAoWQWR2ZXJ0aXNpbmdQYXJhbXNF" + "bnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAk6AjgBQhZaFHB4L3By" + "b3RvL3Byb3RvX2NzbXNnYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(CS_SdkPayCheck), CS_SdkPayCheck.Parser, new string[1] { "RechargeId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_SdkPayCheck), SC_SdkPayCheck.Parser, new string[2] { "RechargeId", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_RechargeSuccess), SC_RechargeSuccess.Parser, new string[6] { "RechargeId", "FirstRecharge", "Transparent", "AdvertisingParams", "Amount", "Source" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
