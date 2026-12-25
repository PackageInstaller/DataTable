using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GMCmdReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GMCmdReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgtHTUNtZC5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sGhJD\r\n            b21tb25EZWZpbmUucHJvdG8iFwoIR01DbWRSZXESCwoDQ21kGAEgASgJInkK\r\n            CEdNQ21kQWNrEg4KBlJlc3VsdBgBIAEoBRILCgNDbWQYAiABKAkSPAoHb3V0\r\n            cHV0cxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9C\r\n            YWdJdGVtSW5mbxISCgpTdWNjZXNzQ21kGAQgAygJYgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(GMCmdReq), GMCmdReq.Parser, new string[1] { "Cmd" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GMCmdAck), GMCmdAck.Parser, new string[4] { "Result", "Cmd", "outputs", "SuccessCmd" }, null, null, null)
		}));
	}
}
