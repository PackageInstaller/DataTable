using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenPropertyQualityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenPropertyQualityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhRmVuZ1NoZW5Qcm9wZXJ0eVF1YWxpdHkucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvInoKIUNvbmZpZ0RhdGFGZW5nU2hlblByb3Bl\r\n            cnR5UXVhbGl0eRIKCgJJRBgCIAEoBRJJChRDaGFyYWN0ZXJQcm9wZXJ0eVF1\r\n            YRgDIAMoCzIrLkJsYWNrSmFjay5Db25maWdEYXRhLkNoYXJhY3RlclByb3Bl\r\n            cnR5SW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenPropertyQuality), ConfigDataFengShenPropertyQuality.Parser, new string[2] { "ID", "CharacterPropertyQua" }, null, null, null)
		}));
	}
}
