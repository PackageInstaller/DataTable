using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ClientFuncEntryReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ClientFuncEntryReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChVDbGllbnRGdW5jRW50cnkucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbCI1ChhDbGllbnRGdW5jRW50cnlVcGRhdGVOdGYSGQoRQ2xpZW50\r\n            RnVuY0VudHJpZXMYASADKAViBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ClientFuncEntryUpdateNtf), ClientFuncEntryUpdateNtf.Parser, new string[1] { "ClientFuncEntries" }, null, null, null)
		}));
	}
}
