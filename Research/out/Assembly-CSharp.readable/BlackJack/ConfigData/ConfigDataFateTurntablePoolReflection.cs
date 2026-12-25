using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFateTurntablePoolReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFateTurntablePoolReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRmF0ZVR1cm50YWJsZVBvb2wucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIlAKG0NvbmZpZ0RhdGFGYXRlVHVybnRhYmxlUG9vbBIK\r\n            CgJJRBgCIAEoBRITCgtMb3R0ZXJ5VGltZRgDIAEoBRIQCghQb29sQ29uZhgE\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFateTurntablePool), ConfigDataFateTurntablePool.Parser, new string[3] { "ID", "LotteryTime", "PoolConf" }, null, null, null)
		}));
	}
}
