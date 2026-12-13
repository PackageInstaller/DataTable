using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneActionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneActionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhQmF0dGxlU2NlbmVBY3Rpb25JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKiBAofQ29uZmlnRGF0YUJhdHRsZVNjZW5lQWN0\r\n            aW9uSW5mbxIKCgJJRBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEj8KCkFj\r\n            dGlvblR5cGUYBCABKA4yKy5CbGFja0phY2suQ29uZmlnRGF0YS5CYXR0bGVT\r\n            Y2VuZUFjdGlvblR5cGUSDgoGUGFyYW0xGAUgAygFEg4KBlBhcmFtMhgGIAMo\r\n            BRIyCgZQYXJhbTMYByADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0YS5Hcmlk\r\n            UG9zaXRpb24SDgoGUGFyYW00GAggAygFEg4KBlBhcmFtNRgJIAEoCRIOCgZQ\r\n            YXJhbTYYCiADKAUSMgoGUGFyYW03GAsgAygLMiIuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuR3JpZFBvc2l0aW9uEg4KBlBhcmFtOBgMIAMoBRIOCgZQYXJhbTkY\r\n            DSADKAUSDwoHUGFyYW0xMBgOIAMoBRIPCgdQYXJhbTExGA8gAygFEg8KB1Bh\r\n            cmFtMTIYECABKAUSDwoHUGFyYW0xMxgRIAMoBRISCgpTa2lwQ29uZElkGBIg\r\n            ASgFEhcKD0FjdGlvblNvdW5kTmFtZRgTIAEoCRIPCgdQYXJhbTE0GBQgASgJ\r\n            Eg8KB1BhcmFtMTUYFSADKAUSMwoHUGFyYW0xNhgWIAMoCzIiLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkdyaWRQb3NpdGlvbmIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneActionInfo), ConfigDataBattleSceneActionInfo.Parser, new string[21]
			{
				"ID", "VersionTag", "ActionType", "Param1", "Param2", "Param3", "Param4", "Param5", "Param6", "Param7",
				"Param8", "Param9", "Param10", "Param11", "Param12", "Param13", "SkipCondId", "ActionSoundName", "Param14", "Param15",
				"Param16"
			}, null, null, null)
		}));
	}
}
