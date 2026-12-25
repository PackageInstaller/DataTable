using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOldRegionLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOldRegionLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhT2xkUmVnaW9uTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byL8BAocQ29uZmlnRGF0YU9sZFJlZ2lvbkxldmVsSW5m\r\n            bxIKCgJJRBgCIAEoBRIQCghQcmVMZXZlbBgDIAEoBRJFCg5Db3B5QmF0dGxl\r\n            VHlwZRgEIAEoDjItLkJsYWNrSmFjay5Db25maWdEYXRhLk9sZFJlZ2lvbkNv\r\n            cHlCYXR0bGVUeXBlEhoKEkZpcnN0RW5lcmd5U3VjY2VzcxgFIAEoBRIVCg1F\r\n            bmVyZ3lTdWNjZXNzGAYgASgFEhIKCkVuZXJneUZhaWwYByABKAUSGQoRRmly\r\n            c3RSZXdhcmREcm9wSWQYCCABKAUSDgoGRHJvcElkGAkgASgFEhYKDlRlYW1Q\r\n            bHVzRHJvcElkGAogASgFEhkKEVRlYW1SZXRyZWF0RW5lcmd5GAsgASgFEhYK\r\n            DkZpcnN0UGxheWVyRXhwGAwgASgFEhEKCVBsYXllckV4cBgNIAEoBRIUCgxG\r\n            aXJzdENoYXJFeHAYDiABKAUSDwoHQ2hhckV4cBgPIAEoBRIUCgxNb25zdGVy\r\n            TGV2ZWwYECABKAUSFQoNQmF0dGxlU2NlbmVJZBgRIAEoBRIZChFUZWFtQmF0\r\n            dGxlU2NlbmVJZBgSIAEoBRIMCgRJY29uGBMgASgJEhQKDFNob3dNb25zdGVy\r\n            cxgUIAMoBRIZChFNb2RlbFNob3dNb25zdGVycxgVIAMoBRIWCg5UZWFtTW9u\r\n            c3RlclBvcxgWIAEoCRIZChFSZWNvbW1hbmRQcm9wZXJ0eRgXIAMoBRIVCg1S\r\n            ZWNvbW1hbmRDaGFyGBggAygFEhIKCk5hbWVTdHJLZXkYGSABKAkSGwoTQXR0\r\n            cmlidXRlRGVzY1N0cktleRgaIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOldRegionLevelInfo), ConfigDataOldRegionLevelInfo.Parser, new string[25]
			{
				"ID", "PreLevel", "CopyBattleType", "FirstEnergySuccess", "EnergySuccess", "EnergyFail", "FirstRewardDropId", "DropId", "TeamPlusDropId", "TeamRetreatEnergy",
				"FirstPlayerExp", "PlayerExp", "FirstCharExp", "CharExp", "MonsterLevel", "BattleSceneId", "TeamBattleSceneId", "Icon", "ShowMonsters", "ModelShowMonsters",
				"TeamMonsterPos", "RecommandProperty", "RecommandChar", "NameStrKey", "AttributeDescStrKey"
			}, null, null, null)
		}));
	}
}
