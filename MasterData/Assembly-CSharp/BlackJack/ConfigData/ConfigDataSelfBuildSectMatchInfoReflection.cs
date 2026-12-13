using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectMatchInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectMatchInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU2VsZkJ1aWxkU2VjdE1hdGNoSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ipQIKIENvbmZpZ0RhdGFTZWxmQnVpbGRTZWN0\r\n            TWF0Y2hJbmZvEgoKAklEGAIgASgFEhIKCkZvcmNlUmFuZ2UYAyADKAUSEQoJ\r\n            VGFyZ2V0TnVtGAQgASgFEhcKD01hdGNoRm9yY2VSYW5nZRgFIAMoBRIXCg9N\r\n            YXRjaExldmVsUmFuZ2UYBiADKAUSOwoMTWF0Y2hFeHRlbmRzGAcgAygLMiUu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuTWF0Y2hFeHRlbmRSdWxlEhwKFEZpcnN0\r\n            TWF0Y2hSb2JvdFRpbWVzGAggASgFEhcKD0JhdHRsZUZhaWxUaW1lcxgJIAEo\r\n            BRIUCgxVc2VSb2JvdEZpbGwYCiABKAUSEgoKRGVzY1N0cktleRgLIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectMatchInfo), ConfigDataSelfBuildSectMatchInfo.Parser, new string[10] { "ID", "ForceRange", "TargetNum", "MatchForceRange", "MatchLevelRange", "MatchExtends", "FirstMatchRobotTimes", "BattleFailTimes", "UseRobotFill", "DescStrKey" }, null, null, null)
		}));
	}
}
