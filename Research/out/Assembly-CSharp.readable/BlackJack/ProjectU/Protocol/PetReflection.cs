using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class PetReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PetReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CglQZXQucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbCIaCglQ\r\n            ZXRTZXRSZXESDQoFUGV0SWQYASABKAUiKgoJUGV0U2V0QWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRINCgVQZXRJZBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(PetSetReq), PetSetReq.Parser, new string[1] { "PetId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PetSetAck), PetSetAck.Parser, new string[2] { "Result", "PetId" }, null, null, null)
		}));
	}
}
