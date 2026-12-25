using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShareActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShareActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhU2hhcmVBY3Rpdml0eUluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIoICChtDb25maWdEYXRhU2hhcmVBY3Rpdml0eUluZm8S\r\n            CgoCSUQYAiABKAUSDAoETmFtZRgDIAEoCRITCgtTdGF0aWNJbWFnZRgEIAEo\r\n            CRIWCg5QdWJsaWNpemVJbWFnZRgFIAEoCRIWCg5DYXJkUG9vbEluZm9JZBgG\r\n            IAEoBRIPCgdWZWRpb0lkGAcgASgFEiEKGVNoYXJlUmV3YXJkTWFpbFRlbXBs\r\n            YXRlSWQYCCABKAUSPQoISnVtcFR5cGUYCSABKA4yKy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5TaGFyZUFjdGl2aXR5SnVtcFR5cGUSEQoJSnVtcFBhcmFtGAog\r\n            ASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShareActivityInfo), ConfigDataShareActivityInfo.Parser, new string[9] { "ID", "Name", "StaticImage", "PublicizeImage", "CardPoolInfoId", "VedioId", "ShareRewardMailTemplateId", "JumpType", "JumpParam" }, null, null, null)
		}));
	}
}
