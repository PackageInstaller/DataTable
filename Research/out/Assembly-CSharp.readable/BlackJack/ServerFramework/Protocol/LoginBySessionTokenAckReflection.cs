using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public static class LoginBySessionTokenAckReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LoginBySessionTokenAckReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxMb2dpbkJ5U2Vzc2lvblRva2VuQWNrLnByb3RvEiJCbGFja0phY2suU2Vy\r\n            dmVyRnJhbWV3b3JrLlByb3RvY29sIjwKFkxvZ2luQnlTZXNzaW9uVG9rZW5B\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEhIKClNlc3Npb25LZXkYAiABKARiBnByb3Rv\r\n            Mw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LoginBySessionTokenAck), LoginBySessionTokenAck.Parser, new string[2] { "Result", "SessionKey" }, null, null, null)
		}));
	}
}
