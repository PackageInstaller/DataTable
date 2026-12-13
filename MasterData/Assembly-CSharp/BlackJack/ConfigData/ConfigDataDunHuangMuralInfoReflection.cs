using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDunHuangMuralInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDunHuangMuralInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRHVuSHVhbmdNdXJhbEluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvImMKG0NvbmZpZ0RhdGFEdW5IdWFuZ011cmFsSW5mbxIK\r\n            CgJJRBgCIAEoBRIRCglQYWludExpc3QYAyADKAUSEQoJU2hhcmVNYWlsGAQg\r\n            ASgFEhIKCkFjdGl2aXR5SWQYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangMuralInfo), ConfigDataDunHuangMuralInfo.Parser, new string[4] { "ID", "PaintList", "ShareMail", "ActivityId" }, null, null, null)
		}));
	}
}
