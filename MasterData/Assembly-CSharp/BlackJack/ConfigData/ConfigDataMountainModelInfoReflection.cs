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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhTW91bnRhaW5Nb2RlbEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIvABChtDb25maWdEYXRhTW91bnRhaW5Nb2RlbEluZm8S\n            CgoCSUQYAiABKAUSQAoJVG91Y2hUeXBlGAMgASgOMi0uQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuTW91bnRhaW5Ub3VjaE1vdGlvblR5cGUSGQoRRGlzdHJveUFm\n            dGVyVG91Y2gYBCABKAgSDgoGSGVpZ2h0GAUgASgCEg0KBURlcHRoGAYgASgC\n            Eg4KBk9mZnNldBgHIAEoAhIMCgRSb3RYGAggASgCEgwKBFJvdFkYCSABKAIS\n            DAoEUm90WhgKIAEoAhIPCgdSZXNQYXRoGAsgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainModelInfo), ConfigDataMountainModelInfo.Parser, new string[10] { "ID", "TouchType", "DistroyAfterTouch", "Height", "Depth", "Offset", "RotX", "RotY", "RotZ", "ResPath" }, null, null, null)
		}));
	}
}
