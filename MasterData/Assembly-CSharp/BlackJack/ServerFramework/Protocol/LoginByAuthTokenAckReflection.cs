using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public static class LoginByAuthTokenAckReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LoginByAuthTokenAckReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlMb2dpbkJ5QXV0aFRva2VuQWNrLnByb3RvEiJCbGFja0phY2suU2VydmVy\r\n            RnJhbWV3b3JrLlByb3RvY29sIlEKE0xvZ2luQnlBdXRoVG9rZW5BY2sSDgoG\r\n            UmVzdWx0GAEgASgFEhQKDE5lZWRSZWRpcmVjdBgCIAEoCBIUCgxTZXNzaW9u\r\n            VG9rZW4YAyABKAkiKAoTU2VydmVyRGlzY29ubmVjdE50ZhIRCglFcnJvckNv\r\n            ZGUYASABKAUiFAoSU2VydmVySGVhcnRCZWF0TnRmYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(LoginByAuthTokenAck), LoginByAuthTokenAck.Parser, new string[3] { "Result", "NeedRedirect", "SessionToken" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ServerDisconnectNtf), ServerDisconnectNtf.Parser, new string[1] { "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ServerHeartBeatNtf), ServerHeartBeatNtf.Parser, null, null, null, null)
		}));
	}
}
