using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMissionCompleteCondExtendParamInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMissionCompleteCondExtendParamInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhTWlzc2lvbkNvbXBsZXRlQ29uZEV4dGVuZFBhcmFtSW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iUwosQ29uZmlnRGF0YU1p\r\n            c3Npb25Db21wbGV0ZUNvbmRFeHRlbmRQYXJhbUluZm8SCgoCSUQYAiABKAUS\r\n            FwoPRXh0ZW5kTGlzdFBhcmFtGAMgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMissionCompleteCondExtendParamInfo), ConfigDataMissionCompleteCondExtendParamInfo.Parser, new string[2] { "ID", "ExtendListParam" }, null, null, null)
		}));
	}
}
