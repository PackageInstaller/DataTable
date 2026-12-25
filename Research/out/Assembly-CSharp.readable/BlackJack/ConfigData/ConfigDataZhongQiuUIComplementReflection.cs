using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataZhongQiuUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataZhongQiuUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhWmhvbmdRaXVVSUNvbXBsZW1lbnQucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvInMKHkNvbmZpZ0RhdGFaaG9uZ1FpdVVJQ29tcGxl\r\n            bWVudBIKCgJJRBgCIAEoBRIRCglTdGFtcEljb24YAyABKAkSGAoQQm9va1Rp\r\n            dGxlMVN0cktleRgEIAEoCRIYChBCb29rVGl0bGUyU3RyS2V5GAUgASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataZhongQiuUIComplement), ConfigDataZhongQiuUIComplement.Parser, new string[4] { "ID", "StampIcon", "BookTitle1StrKey", "BookTitle2StrKey" }, null, null, null)
		}));
	}
}
