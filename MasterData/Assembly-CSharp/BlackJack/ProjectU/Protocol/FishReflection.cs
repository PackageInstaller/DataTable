using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class FishReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FishReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpGaXNoLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wiRQoR\r\n            RmlzaEdhbWVGaW5pc2hSZXESDwoHTGV2ZWxJZBgBIAEoBRINCgVTY29yZRgC\r\n            IAEoBRIQCghGaXNoTGlzdBgDIAMoBSJVChFGaXNoR2FtZUZpbmlzaEFjaxIO\r\n            CgZSZXN1bHQYASABKAUSDwoHTGV2ZWxJZBgCIAEoBRINCgVTY29yZRgDIAEo\r\n            BRIQCghGaXNoTGlzdBgEIAMoBSI/ChBQcm9GaXNoU2NvcmVJbmZvEg4KBlVz\r\n            ZXJJZBgBIAEoCRIMCgROYW1lGAIgASgJEg0KBVNjb3JlGAMgASgFIhUKE0Zp\r\n            c2hHZXRTY29yZUluZm9SZXEiawoTRmlzaEdldFNjb3JlSW5mb0FjaxIOCgZS\r\n            ZXN1bHQYASABKAUSRAoNU2NvcmVJbmZvTGlzdBgCIAMoCzItLkJsYWNrSmFj\r\n            ay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9GaXNoU2NvcmVJbmZvYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(FishGameFinishReq), FishGameFinishReq.Parser, new string[3] { "LevelId", "Score", "FishList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FishGameFinishAck), FishGameFinishAck.Parser, new string[4] { "Result", "LevelId", "Score", "FishList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProFishScoreInfo), ProFishScoreInfo.Parser, new string[3] { "UserId", "Name", "Score" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FishGetScoreInfoReq), FishGetScoreInfoReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(FishGetScoreInfoAck), FishGetScoreInfoAck.Parser, new string[2] { "Result", "ScoreInfoList" }, null, null, null)
		}));
	}
}
