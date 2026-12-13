using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDialogMonitorInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDialogMonitorInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRGlhbG9nTW9uaXRvckluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvImgKG0NvbmZpZ0RhdGFEaWFsb2dNb25pdG9ySW5mbxIK\r\n            CgJJRBgCIAEoBRITCgtGaXJlRXZlbnRJZBgDIAEoBRISCgpJc0NvbXBsZXRl\r\n            GAQgASgIEhQKDERpYWxvZ0lkTGlzdBgFIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDialogMonitorInfo), ConfigDataDialogMonitorInfo.Parser, new string[4] { "ID", "FireEventId", "IsComplete", "DialogIdList" }, null, null, null)
		}));
	}
}
