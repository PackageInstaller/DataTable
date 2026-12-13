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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhT2xkUmVnaW9uTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byL8BAocQ29uZmlnRGF0YU9sZFJlZ2lvbkxldmVsSW5m\n            bxIKCgJJRBgCIAEoBRIQCghQcmVMZXZlbBgDIAEoBRJFCg5Db3B5QmF0dGxl\n            VHlwZRgEIAEoDjItLkJsYWNrSmFjay5Db25maWdEYXRhLk9sZFJlZ2lvbkNv\n            cHlCYXR0bGVUeXBlEhoKEkZpcnN0RW5lcmd5U3VjY2VzcxgFIAEoBRIVCg1F\n            bmVyZ3lTdWNjZXNzGAYgASgFEhIKCkVuZXJneUZhaWwYByABKAUSGQoRRmly\n            c3RSZXdhcmREcm9wSWQYCCABKAUSDgoGRHJvcElkGAkgASgFEhYKDlRlYW1Q\n            bHVzRHJvcElkGAogASgFEhkKEVRlYW1SZXRyZWF0RW5lcmd5GAsgASgFEhYK\n            DkZpcnN0UGxheWVyRXhwGAwgASgFEhEKCVBsYXllckV4cBgNIAEoBRIUCgxG\n            aXJzdENoYXJFeHAYDiABKAUSDwoHQ2hhckV4cBgPIAEoBRIUCgxNb25zdGVy\n            TGV2ZWwYECABKAUSFQoNQmF0dGxlU2NlbmVJZBgRIAEoBRIZChFUZWFtQmF0\n            dGxlU2NlbmVJZBgSIAEoBRIMCgRJY29uGBMgASgJEhQKDFNob3dNb25zdGVy\n            cxgUIAMoBRIZChFNb2RlbFNob3dNb25zdGVycxgVIAMoBRIWCg5UZWFtTW9u\n            c3RlclBvcxgWIAEoCRIZChFSZWNvbW1hbmRQcm9wZXJ0eRgXIAMoBRIVCg1S\n            ZWNvbW1hbmRDaGFyGBggAygFEhIKCk5hbWVTdHJLZXkYGSABKAkSGwoTQXR0\n            cmlidXRlRGVzY1N0cktleRgaIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
