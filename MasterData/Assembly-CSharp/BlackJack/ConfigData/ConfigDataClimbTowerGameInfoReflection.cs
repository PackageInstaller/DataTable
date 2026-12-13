using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerGameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerGameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhQ2xpbWJUb3dlckdhbWVJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKXBQocQ29uZmlnRGF0YUNsaW1iVG93ZXJHYW1lSW5m\n            bxIKCgJJRBgCIAEoBRIMCgROYW1lGAMgASgJEjoKCFBsYXlUeXBlGAQgASgO\n            MiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpbWJUb3dlclBsYXlUeXBlEgwK\n            BERlc2MYBSABKAkSEgoKU3RhcnRQb2ludBgGIAMoBRIQCghFbmRQb2ludBgH\n            IAMoBRIRCglBY3RvclBvb2wYCCABKAUSEwoLQWN0b3JOdW1iZXIYCSABKAUS\n            EgoKQ3VycmVuY2llcxgKIAMoBRIfChdVbmxvY2tJbnRlcmZhY2VFdmVudElk\n            cxgLIAMoBRI/ChNSZXZpdmVDaGFyYWN0ZXJDb3N0GAwgAygLMiIuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQ3VycmVuY3lDb3N0EhoKEkRhaWx5Q2hhbGxlbmdl\n            Q291dBgNIAEoBRJCCgxGcmVlQ3VycmVuY3kYDiADKAsyLC5CbGFja0phY2su\n            Q29uZmlnRGF0YS5DbGltYlRvd2VySW5pdEN1cnJlbmN5EhIKCkxpbWl0YXRv\n            cnMYDyADKAUSUgoUQWN0b3JVbmxvY2tDb25kaXRpb24YECADKAsyNC5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5DbGltYlRvd2VyQWN0b3JVbmxvY2tDb25kaXRp\n            b24SKAogVHJlYXN1cmVDYXJkRHJvcEZyZWVSZWZyZXNoQ291bnQYESABKAUS\n            RwobVHJlYXN1cmVDYXJkRHJvcFJlZnJlc2hDb3N0GBIgAygLMiIuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuQ3VycmVuY3lDb3N0EhQKDERpc3BsYXlJdGVtcxgT\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerGameInfo), ConfigDataClimbTowerGameInfo.Parser, new string[18]
			{
				"ID", "Name", "PlayType", "Desc", "StartPoint", "EndPoint", "ActorPool", "ActorNumber", "Currencies", "UnlockInterfaceEventIds",
				"ReviveCharacterCost", "DailyChallengeCout", "FreeCurrency", "Limitators", "ActorUnlockCondition", "TreasureCardDropFreeRefreshCount", "TreasureCardDropRefreshCost", "DisplayItems"
			}, null, null, null)
		}));
	}
}
