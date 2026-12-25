using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouWayPointLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouWayPointLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhWGl5b3VXYXlQb2ludExldmVsSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ingIKIENvbmZpZ0RhdGFYaXlvdVdheVBvaW50\r\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEg0KBUxldmVsGAMgASgFEhMKC0xldmVs\r\n            V2VpZ2h0GAQgASgFEg4KBkdhbWVJZBgFIAEoBRIVCg1NaW5Qb2ludENvdW50\r\n            GAYgASgFEhUKDU1heFBvaW50Q291bnQYByABKAUSQgoTR3JvdXBXZWlnaHRJ\r\n            dGVtTGlzdBgIIAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLlhpeW91V2Vp\r\n            Z2h0SXRlbRIYChBGaXhlZEdyb3VwSWRMaXN0GAkgAygFEhoKEkV2ZW50QWZ0\r\n            ZXJDb21wbGV0ZRgKIAEoBRISCgpEZXNjU3RyS2V5GAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouWayPointLevelInfo), ConfigDataXiyouWayPointLevelInfo.Parser, new string[10] { "ID", "Level", "LevelWeight", "GameId", "MinPointCount", "MaxPointCount", "GroupWeightItemList", "FixedGroupIdList", "EventAfterComplete", "DescStrKey" }, null, null, null)
		}));
	}
}
