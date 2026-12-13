using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public static class LoginBySessionTokenReqReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LoginBySessionTokenReqReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxMb2dpbkJ5U2Vzc2lvblRva2VuUmVxLnByb3RvEiJCbGFja0phY2suU2Vy\r\n            dmVyRnJhbWV3b3JrLlByb3RvY29sIpcBChZMb2dpbkJ5U2Vzc2lvblRva2Vu\r\n            UmVxEhQKDFNlc3Npb25Ub2tlbhgBIAEoCRIVCg1DbGllbnRWZXJzaW9uGAIg\r\n            ASgJEhQKDExvY2FsaXphdGlvbhgDIAEoCRIVCg1DdXJyQ2hhbm5lbElkGAQg\r\n            ASgFEhUKDUJvcm5DaGFubmVsSWQYBSABKAUSDAoERUNJRBgGIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LoginBySessionTokenReq), LoginBySessionTokenReq.Parser, new string[6] { "SessionToken", "ClientVersion", "Localization", "CurrChannelId", "BornChannelId", "ECID" }, null, null, null)
		}));
	}
}
