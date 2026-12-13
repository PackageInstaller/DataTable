using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public static class LoginByAuthTokenReqReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LoginByAuthTokenReqReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlMb2dpbkJ5QXV0aFRva2VuUmVxLnByb3RvEiJCbGFja0phY2suU2VydmVy\r\n            RnJhbWV3b3JrLlByb3RvY29sIpsBChNMb2dpbkJ5QXV0aFRva2VuUmVxEhEK\r\n            CUF1dGhUb2tlbhgBIAEoCRIVCg1DbGllbnRWZXJzaW9uGAIgASgJEhYKDkNs\r\n            aWVudERldmljZUlkGAMgASgJEhQKDExvY2FsaXphdGlvbhgEIAEoCRIVCg1D\r\n            dXJyQ2hhbm5lbElkGAUgASgFEhUKDUJvcm5DaGFubmVsSWQYBiABKAUiKAoS\r\n            Q2xpZW50SGVhcnRCZWF0TnRmEhIKClNlcnZlclRpbWUYASABKANiBnByb3Rv\r\n            Mw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(LoginByAuthTokenReq), LoginByAuthTokenReq.Parser, new string[6] { "AuthToken", "ClientVersion", "ClientDeviceId", "Localization", "CurrChannelId", "BornChannelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ClientHeartBeatNtf), ClientHeartBeatNtf.Parser, new string[1] { "ServerTime" }, null, null, null)
		}));
	}
}
