using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWayPointEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWayPointEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhV2F5UG9pbnRFdmVudEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIroKChtDb25maWdEYXRhV2F5UG9pbnRFdmVudEluZm8S\n            CgoCSUQYAiABKAUSEgoKVmVyc2lvblRhZxgDIAEoBRI6CglFdmVudFR5cGUY\n            BCABKA4yJy5CbGFja0phY2suQ29uZmlnRGF0YS5XYXlQb2ludEV2ZW50VHlw\n            ZRI9CghGdW5jVHlwZRgFIAEoDjIrLkJsYWNrSmFjay5Db25maWdEYXRhLldh\n            eVBvaW50RXZlbnRGdW5jVHlwZRIVCg1GdW5jVHlwZVBhcmFtGAYgASgFEhYK\n            DkZ1bmNUeXBlUGFyYW0yGAcgASgFEkIKDUV2ZW50U2hvd1R5cGUYCCABKA4y\n            Ky5CbGFja0phY2suQ29uZmlnRGF0YS5XYXlQb2ludEV2ZW50U2hvd1R5cGUS\n            EwoLV2F5UG9pbnRJZHMYCSADKAUSEwoLQ2hhckltYWdlSWQYCiABKAUSEgoK\n            TW90aW9uTmFtZRgLIAEoCRITCgtFbW90aW9uTmFtZRgMIAEoCRINCgVNb2Rl\n            bBgNIAEoCRIOCgZDaGFySWQYDiABKAUSDwoHTWFwSWNvbhgPIAEoCRIQCghN\n            YXBJY29uWRgQIAEoBRIPCgdUaXBJY29uGBEgASgJEhAKCFRpcEljb25ZGBIg\n            ASgFEhAKCEl0ZW1JY29uGBMgASgJEhAKCElzRGFuZ2VyGBQgASgIEhIKCklz\n            VHJlYXN1cmUYFSABKAgSEwoLRGlhbG9nRXZlbnQYFiABKAUSFgoORGlhbG9n\n            QmVmb3JlSWQYFyABKAUSFQoNRGlhbG9nQWZ0ZXJJZBgYIAEoBRIaChJDdXRJ\n            blZpZGVvSWRCZWZvcmUYGSABKAUSFAoMQ3V0SW5WaWRlb0lkGBogASgFEj0K\n            EERpc3BsYXlDb25kaXRpb24YGyADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0\n            YS5Db25kaXRpb25JbmZvEjwKD1VubG9ja0NvbmRpdGlvbhgcIAMoCzIjLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SPwoSRGlzYXBwZWFy\n            Q29uZGl0aW9uGB0gAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0\n            aW9uSW5mbxIcChRGaXJzdFBsYXllckV4cFJld2FyZBgeIAEoBRIXCg9QbGF5\n            ZXJFeHBSZXdhcmQYHyABKAUSHwoXRmlyc3RDaGFyYWN0ZXJFeHBSZXdhcmQY\n            ICABKAUSGgoSQ2hhcmFjdGVyRXhwUmV3YXJkGCEgASgFEhoKEkZpcnN0RW5l\n            cmd5U3VjY2VzcxgiIAEoBRIVCg1FbmVyZ3lTdWNjZXNzGCMgASgFEhIKCkVu\n            ZXJneUZhaWwYJCABKAUSGQoRRmlyc3RSZXdhcmREcm9wSWQYJSABKAUSFAoM\n            UmV3YXJkRHJvcElkGCYgASgFEg4KBlRvQ2FtcBgnIAEoCBISCgpDb21iYXRJ\n            ZGxlGCggASgIEhoKEkRpc3BsYXlTaG93U3RhdGVJZBgpIAEoBRIZChFVbkxv\n            Y2tTaG93U3RhdGVJZBgqIAEoBRIbChNDb21wbGV0ZVNob3dTdGF0ZUlkGCsg\n            ASgFEhQKDEZpbmRQYXRoU2tpcBgsIAEoCBIbChNDb21wbGV0ZUJhY2tUb1dv\n            cmxkGC0gASgIEhEKCVdpbkJ1ZmZJZBguIAEoBRIXCg9TaG93U3RhZ2VDaGFy\n            SWQYLyADKAUSEgoKTmFtZVN0cktleRgwIAEoCRISCgpEZXNjU3RyS2V5GDEg\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWayPointEventInfo), ConfigDataWayPointEventInfo.Parser, new string[48]
			{
				"ID", "VersionTag", "EventType", "FuncType", "FuncTypeParam", "FuncTypeParam2", "EventShowType", "WayPointIds", "CharImageId", "MotionName",
				"EmotionName", "Model", "CharId", "MapIcon", "MapIconY", "TipIcon", "TipIconY", "ItemIcon", "IsDanger", "IsTreasure",
				"DialogEvent", "DialogBeforeId", "DialogAfterId", "CutInVideoIdBefore", "CutInVideoId", "DisplayCondition", "UnlockCondition", "DisappearCondition", "FirstPlayerExpReward", "PlayerExpReward",
				"FirstCharacterExpReward", "CharacterExpReward", "FirstEnergySuccess", "EnergySuccess", "EnergyFail", "FirstRewardDropId", "RewardDropId", "ToCamp", "CombatIdle", "DisplayShowStateId",
				"UnLockShowStateId", "CompleteShowStateId", "FindPathSkip", "CompleteBackToWorld", "WinBuffId", "ShowStageCharId", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
