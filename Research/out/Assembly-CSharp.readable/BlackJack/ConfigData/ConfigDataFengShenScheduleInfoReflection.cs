using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenScheduleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenScheduleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRmVuZ1NoZW5TY2hlZHVsZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIoYBCh5Db25maWdEYXRhRmVuZ1NoZW5TY2hlZHVs\r\n            ZUluZm8SCgoCSUQYAiABKAUSFgoOTmV4dFNjaGVkdWxlSWQYAyABKAUSEwoL\r\n            SXNMb29wU3RhcnQYBCABKAgSEQoJSXNMb29wRW5kGAUgASgIEhgKEElzQmF0\r\n            dGxlU2NoZWR1bGUYBiABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenScheduleInfo), ConfigDataFengShenScheduleInfo.Parser, new string[5] { "ID", "NextScheduleId", "IsLoopStart", "IsLoopEnd", "IsBattleSchedule" }, null, null, null)
		}));
	}
}
