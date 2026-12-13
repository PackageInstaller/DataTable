using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainModelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainModelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhTW91bnRhaW5Nb2RlbEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIvABChtDb25maWdEYXRhTW91bnRhaW5Nb2RlbEluZm8S\r\n            CgoCSUQYAiABKAUSQAoJVG91Y2hUeXBlGAMgASgOMi0uQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuTW91bnRhaW5Ub3VjaE1vdGlvblR5cGUSGQoRRGlzdHJveUFm\r\n            dGVyVG91Y2gYBCABKAgSDgoGSGVpZ2h0GAUgASgCEg0KBURlcHRoGAYgASgC\r\n            Eg4KBk9mZnNldBgHIAEoAhIMCgRSb3RYGAggASgCEgwKBFJvdFkYCSABKAIS\r\n            DAoEUm90WhgKIAEoAhIPCgdSZXNQYXRoGAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainModelInfo), ConfigDataMountainModelInfo.Parser, new string[10] { "ID", "TouchType", "DistroyAfterTouch", "Height", "Depth", "Offset", "RotX", "RotY", "RotZ", "ResPath" }, null, null, null)
		}));
	}
}
