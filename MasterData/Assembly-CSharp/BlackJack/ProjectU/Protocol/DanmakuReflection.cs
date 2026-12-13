using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class DanmakuReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DanmakuReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg1EYW5tYWt1LnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wa\r\n            EkNvbW1vbkRlZmluZS5wcm90byI/ChJMZXZlbERhbm1ha3VHZXRSZXESEgoK\r\n            QmF0dGxlVHlwZRgBIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAIgASgFImgKEkxl\r\n            dmVsRGFubWFrdUdldEFjaxIOCgZSZXN1bHQYASABKAUSQgoMTGV2ZWxEYW5t\r\n            YWt1GAIgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0xl\r\n            dmVsRGFubWFrdSKBAQoTTGV2ZWxEYW5tYWt1UG9zdFJlcRISCgpCYXR0bGVU\r\n            eXBlGAEgASgFEhUKDUJhdHRsZVNjZW5lSWQYAiABKAUSPwoFRW50cnkYAyAB\r\n            KAsyMC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvUG9zdERhbm1h\r\n            a3VFbnRyeSJmChNMZXZlbERhbm1ha3VQb3N0QWNrEg4KBlJlc3VsdBgBIAEo\r\n            BRI/CgVFbnRyeRgCIAEoCzIwLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bC5Qcm9Qb3N0RGFubWFrdUVudHJ5YgZwcm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(LevelDanmakuGetReq), LevelDanmakuGetReq.Parser, new string[2] { "BattleType", "BattleSceneId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LevelDanmakuGetAck), LevelDanmakuGetAck.Parser, new string[2] { "Result", "LevelDanmaku" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LevelDanmakuPostReq), LevelDanmakuPostReq.Parser, new string[3] { "BattleType", "BattleSceneId", "Entry" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(LevelDanmakuPostAck), LevelDanmakuPostAck.Parser, new string[2] { "Result", "Entry" }, null, null, null)
		}));
	}
}
