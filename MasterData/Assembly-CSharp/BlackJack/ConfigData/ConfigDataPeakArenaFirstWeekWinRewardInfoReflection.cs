using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaFirstWeekWinRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaFirstWeekWinRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhUGVha0FyZW5hRmlyc3RXZWVrV2luUmV3YXJkSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iSgopQ29uZmlnRGF0YVBlYWtB\r\n            cmVuYUZpcnN0V2Vla1dpblJld2FyZEluZm8SCgoCSUQYAiABKAUSEQoJRmly\r\n            c3REcm9wGAMgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaFirstWeekWinRewardInfo), ConfigDataPeakArenaFirstWeekWinRewardInfo.Parser, new string[2] { "ID", "FirstDrop" }, null, null, null)
		}));
	}
}
