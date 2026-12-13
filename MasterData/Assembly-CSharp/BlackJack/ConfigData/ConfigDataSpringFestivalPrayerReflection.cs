using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpringFestivalPrayerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpringFestivalPrayerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU3ByaW5nRmVzdGl2YWxQcmF5ZXIucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImoKHkNvbmZpZ0RhdGFTcHJpbmdGZXN0aXZhbFBy\r\n            YXllchIKCgJJRBgCIAEoBRILCgNEYXkYAyABKAUSGAoQU3ByaW5nRmVzdGl2\r\n            YWxJZBgEIAEoBRIVCg1NaXNzaW9uSWRQb29sGAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpringFestivalPrayer), ConfigDataSpringFestivalPrayer.Parser, new string[4] { "ID", "Day", "SpringFestivalId", "MissionIdPool" }, null, null, null)
		}));
	}
}
