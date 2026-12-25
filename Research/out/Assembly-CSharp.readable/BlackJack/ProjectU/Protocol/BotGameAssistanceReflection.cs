using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class BotGameAssistanceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BotGameAssistanceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdCb3RHYW1lQXNzaXN0YW5jZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8aDUJvdEdhbWUucHJvdG8i\r\n            HQobQm90R2FtZUFzc2lzdEFsbFVzZXJzR2V0UmVxIncKG0JvdEdhbWVBc3Np\r\n            c3RBbGxVc2Vyc0dldEFjaxIOCgZSZXN1bHQYASABKAUSSAoJVXNlckluZm9z\r\n            GAIgAygLMjUuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JvdEdh\r\n            bWVBc3Npc3RVc2VySW5mbyIaChhCb3RHYW1lQXNzaXN0R2V0Q2hhcnNSZXEi\r\n            vgEKGEJvdEdhbWVBc3Npc3RHZXRDaGFyc0FjaxIOCgZSZXN1bHQYASABKAUS\r\n            SAoJQ2hhckluZm9zGAIgAygLMjUuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0JvdEdhbWVBc3Npc3RDaGFySW5mbxJICglVc2VySW5mb3MYAyAD\r\n            KAsyNS5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQm90R2FtZUFz\r\n            c2lzdFVzZXJJbmZvIi8KGkJvdEdhbWVBc3Npc3RTZWxlY3RDaGFyUmVxEhEK\r\n            CUFzc2lzdEtleRgCIAEoCSKDAQoaQm90R2FtZUFzc2lzdFNlbGVjdENoYXJB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEhEKCUFzc2lzdEtleRgCIAEoCRJCCghDaGFy\r\n            SW5mbxgDIAEoCzIwLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9D\r\n            aGFySW5zdGFuY2VJbmZvIjAKGkJvdEdhbWVBc3Npc3RSZW1vdmVDaGFyUmVx\r\n            EhIKCkFzc2lzdEtleXMYAiADKAkiQAoaQm90R2FtZUFzc2lzdFJlbW92ZUNo\r\n            YXJBY2sSDgoGUmVzdWx0GAEgASgFEhIKCkFzc2lzdEtleXMYAiADKAkiMAob\r\n            Qm90R2FtZUFzc2lzdENoYXJDb25maXJtUmVxEhEKCUFzc2lzdEtleRgCIAMo\r\n            CSJAChtCb3RHYW1lQXNzaXN0Q2hhckNvbmZpcm1BY2sSDgoGUmVzdWx0GAEg\r\n            ASgFEhEKCUFzc2lzdEtleRgCIAMoCSIuChlCb3RHYW1lQXNzaXN0Q2hhclF1\r\n            ZXJ5UmVxEhEKCUFzc2lzdEtleRgCIAEoCSKCAQoZQm90R2FtZUFzc2lzdENo\r\n            YXJRdWVyeUFjaxIOCgZSZXN1bHQYASABKAUSEQoJQXNzaXN0S2V5GAIgASgJ\r\n            EkIKCENoYXJJbmZvGAMgASgLMjAuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0NoYXJJbnN0YW5jZUluZm8iXAoWQm90R2FtZUFzc2lzdEFpZExv\r\n            Z050ZhJCCgdMb2dJbmZvGAEgASgLMjEuQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0JvdEdhbWVBaWRMb2dJbmZvIrIBChhQcm9Cb3RHYW1lQXNz\r\n            aXN0VXNlckluZm8SRwoLRGlzcGxheUluZm8YASABKAsyMi5CbGFja0phY2su\r\n            UHJvamVjdFUuUHJvdG9jb2wuUHJvQm90R2FtZURpc3BsYXlJbmZvEgwKBFJh\r\n            bmsYAiABKAUSPwoKVXNlckluZm9SVBgDIAEoCzIrLkJsYWNrSmFjay5Qcm9q\r\n            ZWN0VS5Qcm90b2NvbC5Qcm9Vc2VyU3VtbWFyeSJuChhQcm9Cb3RHYW1lQXNz\r\n            aXN0Q2hhckluZm8SDgoGVXNlcklkGAEgASgJEkIKCENoYXJJbmZvGAIgASgL\r\n            MjAuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0NoYXJJbnN0YW5j\r\n            ZUluZm8ixwEKFFByb0JvdEdhbWVBaWRMb2dJbmZvEgoKAklkGAEgASgEEhYK\r\n            DlByb3ZpZGVyVXNlcklkGAIgASgJEhEKCUFpZFVzZXJJZBgDIAEoCRIUCgxB\r\n            aWRVc2VyTGV2ZWwYBCABKAUSEwoLQWlkVXNlck5hbWUYBSABKAkSEQoJQWlk\r\n            Q2hhcklkGAYgAygFEhUKDUJhdHRsZVNjZW5lSWQYByABKAUSEgoKQmF0dGxl\r\n            VHlwZRgIIAEoBRIPCgdMb2dUaW1lGAkgASgDYgZwcm90bzM="), new FileDescriptor[2]
		{
			CommonDefineReflection.Descriptor,
			BotGameReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[16]
		{
			new GeneratedClrTypeInfo(typeof(BotGameAssistAllUsersGetReq), BotGameAssistAllUsersGetReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistAllUsersGetAck), BotGameAssistAllUsersGetAck.Parser, new string[2] { "Result", "UserInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistGetCharsReq), BotGameAssistGetCharsReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistGetCharsAck), BotGameAssistGetCharsAck.Parser, new string[3] { "Result", "CharInfos", "UserInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistSelectCharReq), BotGameAssistSelectCharReq.Parser, new string[1] { "AssistKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistSelectCharAck), BotGameAssistSelectCharAck.Parser, new string[3] { "Result", "AssistKey", "CharInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistRemoveCharReq), BotGameAssistRemoveCharReq.Parser, new string[1] { "AssistKeys" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistRemoveCharAck), BotGameAssistRemoveCharAck.Parser, new string[2] { "Result", "AssistKeys" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistCharConfirmReq), BotGameAssistCharConfirmReq.Parser, new string[1] { "AssistKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistCharConfirmAck), BotGameAssistCharConfirmAck.Parser, new string[2] { "Result", "AssistKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistCharQueryReq), BotGameAssistCharQueryReq.Parser, new string[1] { "AssistKey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistCharQueryAck), BotGameAssistCharQueryAck.Parser, new string[3] { "Result", "AssistKey", "CharInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BotGameAssistAidLogNtf), BotGameAssistAidLogNtf.Parser, new string[1] { "LogInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBotGameAssistUserInfo), ProBotGameAssistUserInfo.Parser, new string[3] { "DisplayInfo", "Rank", "UserInfoRT" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBotGameAssistCharInfo), ProBotGameAssistCharInfo.Parser, new string[2] { "UserId", "CharInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProBotGameAidLogInfo), ProBotGameAidLogInfo.Parser, new string[9] { "Id", "ProviderUserId", "AidUserId", "AidUserLevel", "AidUserName", "AidCharId", "BattleSceneId", "BattleType", "LogTime" }, null, null, null)
		}));
	}
}
