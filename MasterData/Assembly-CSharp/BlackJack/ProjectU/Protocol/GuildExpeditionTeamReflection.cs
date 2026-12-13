using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GuildExpeditionTeamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GuildExpeditionTeamReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChlHdWlsZEV4cGVkaXRpb25UZWFtLnByb3RvEhtCbGFja0phY2suUHJvamVj\r\n            dFUuUHJvdG9jb2wiPAoaR3VpbGRFeHBlZGl0aW9uVGVhbVNhdmVSZXESDQoF\r\n            SW5kZXgYASABKAUSDwoHQ2hhcklkcxgCIAMoBSJMChpHdWlsZEV4cGVkaXRp\r\n            b25UZWFtU2F2ZUFjaxIOCgZSZXN1bHQYASABKAUSDQoFSW5kZXgYAiABKAUS\r\n            DwoHQ2hhcklkcxgDIAMoBWIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(GuildExpeditionTeamSaveReq), GuildExpeditionTeamSaveReq.Parser, new string[2] { "Index", "CharIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GuildExpeditionTeamSaveAck), GuildExpeditionTeamSaveAck.Parser, new string[3] { "Result", "Index", "CharIds" }, null, null, null)
		}));
	}
}
