using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneMoraleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneMoraleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQmF0dGxlU2NlbmVNb3JhbGVJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKQAgofQ29uZmlnRGF0YUJhdHRsZVNjZW5lTW9y\r\n            YWxlSW5mbxIKCgJJRBgCIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAMgASgFEhUK\r\n            DUlzRmlyc3RDb25maWcYBCABKAUSNAoKTW9yYWxlVHlwZRgFIAEoDjIgLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLk1vcmFsZVR5cGUSEQoJSW5pdFBvaW50GAYg\r\n            ASgFEhAKCE1pblBvaW50GAcgASgFEhAKCE1heFBvaW50GAggASgFEhkKEVR1\r\n            cm5TdGFydEFkZFBvaW50GAkgASgFEhcKD1R1cm5FbmRBZGRQb2ludBgKIAEo\r\n            BRISCgpFZmZlY3RJbmZvGAsgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneMoraleInfo), ConfigDataBattleSceneMoraleInfo.Parser, new string[10] { "ID", "BattleSceneId", "IsFirstConfig", "MoraleType", "InitPoint", "MinPoint", "MaxPoint", "TurnStartAddPoint", "TurnEndAddPoint", "EffectInfo" }, null, null, null)
		}));
	}
}
