using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziBattleSectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziBattleSectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhTW96aUJhdHRsZVNlY3Rpb25JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byK8AwofQ29uZmlnRGF0YU1vemlCYXR0bGVTZWN0\r\n            aW9uSW5mbxIKCgJJRBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEhEKCUNv\r\n            bnRlbnRJZBgEIAEoBRIPCgdVSWltYWdlGAUgASgFEgwKBE5leHQYBiABKAUS\r\n            GQoRRGF5c1NpbmNlRnVuY09wZW4YByABKAUSQQoLVW5sb2NrVW5pdHMYCCAD\r\n            KAsyLC5CbGFja0phY2suQ29uZmlnRGF0YS5Nb3ppQm9zc1VuaXRVbmxvY2tJ\r\n            bmZvEhYKDkRpYWxvZ0JlZm9yZUlkGAkgASgFEhUKDURpYWxvZ0FmdGVySWQY\r\n            CiABKAUSGgoSRmlyc3RFbmVyZ3lTdWNjZXNzGAsgASgFEhUKDUJhdHRsZVNj\r\n            ZW5lSWQYDCABKAUSFAoMRmlyc3RDaGFyRXhwGA0gASgFEhYKDkZpcnN0UGxh\r\n            eWVyRXhwGA4gASgFEhkKEUZpcnN0UmV3YXJkRHJvcElkGA8gASgFEg8KB0No\r\n            ZWNrVUkYECABKAUSEgoKTmFtZVN0cktleRgRIAEoCRIZChFTZWN0aW9uRGVz\r\n            Y1N0cktleRgSIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziBattleSectionInfo), ConfigDataMoziBattleSectionInfo.Parser, new string[17]
			{
				"ID", "VersionTag", "ContentId", "UIimage", "Next", "DaysSinceFuncOpen", "UnlockUnits", "DialogBeforeId", "DialogAfterId", "FirstEnergySuccess",
				"BattleSceneId", "FirstCharExp", "FirstPlayerExp", "FirstRewardDropId", "CheckUI", "NameStrKey", "SectionDescStrKey"
			}, null, null, null)
		}));
	}
}
