using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbyssReappearLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbyssReappearLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQWJ5c3NSZWFwcGVhckxldmVsSW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8itwMKIENvbmZpZ0RhdGFBYnlzc1JlYXBwZWFy\n            TGV2ZWxJbmZvEgoKAklEGAIgASgFEj8KCUxldmVsVHlwZRgDIAEoDjIsLkJs\n            YWNrSmFjay5Db25maWdEYXRhLkFieXNzUmVhcHBlYXJMZXZlbFR5cGUSEQoJ\n            Qm9zc0xldmVsGAQgASgFEj8KCkNvbmRpdGlvbnMYBSADKAsyKy5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5BYnlzc1JlYXBwZWFyQ29uZEluZm8SFQoNQmF0dGxl\n            U2NlbmVJZBgGIAEoBRIOCgZCb3NzSWQYByABKAUSEwoLWWlIdWFTa2lsbHMY\n            CCADKAUSRgoNRGFtYWdlUmV3YXJkcxgJIAMoCzIvLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkFieXNzUmVhcHBlYXJEYW1hZ2VSZXdhcmQSEgoKVGl0bGVJbWFn\n            ZRgKIAEoCRISCgpCb3NzM0RQYXRoGAsgASgJEhgKEEJvc3NTcGluZU9mZnNl\n            dFgYDCABKAUSGAoQQm9zc1NwaW5lT2Zmc2V0WRgNIAEoBRISCgpOYW1lU3Ry\n            S2V5GA4gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbyssReappearLevelInfo), ConfigDataAbyssReappearLevelInfo.Parser, new string[13]
			{
				"ID", "LevelType", "BossLevel", "Conditions", "BattleSceneId", "BossId", "YiHuaSkills", "DamageRewards", "TitleImage", "Boss3DPath",
				"BossSpineOffsetX", "BossSpineOffsetY", "NameStrKey"
			}, null, null, null)
		}));
	}
}
