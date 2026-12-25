using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenBattlePlayerCardActionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenBattlePlayerCardActionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU291U2hlbkJhdHRsZVBsYXllckNhcmRBY3Rpb25JbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKmAgorQ29uZmlnRGF0YVNv\r\n            dVNoZW5CYXR0bGVQbGF5ZXJDYXJkQWN0aW9uSW5mbxIKCgJJRBgCIAEoBRJL\r\n            CgpBY3Rpb25UeXBlGAMgASgOMjcuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU291\r\n            U2hlbkJhdHRsZVBsYXllckNhcmRBY3Rpb25UeXBlEjQKCFBvc1BhcmFtGAQg\r\n            AygLMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR3JpZFBvc2l0aW9uEg4KBlBh\r\n            cmFtMRgFIAMoBRIOCgZQYXJhbTIYBiADKAUSSAoNUG9zU2VsZWN0VHlwZRgH\r\n            IAEoDjIxLkJsYWNrSmFjay5Db25maWdEYXRhLlNvdVNoZW5DYXJkRWZmZWN0\r\n            U2VsZWN0VHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenBattlePlayerCardActionInfo), ConfigDataSouShenBattlePlayerCardActionInfo.Parser, new string[6] { "ID", "ActionType", "PosParam", "Param1", "Param2", "PosSelectType" }, null, null, null)
		}));
	}
}
