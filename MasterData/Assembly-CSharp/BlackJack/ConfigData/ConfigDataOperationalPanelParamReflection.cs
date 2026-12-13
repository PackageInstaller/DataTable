using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOperationalPanelParamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOperationalPanelParamReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhT3BlcmF0aW9uYWxQYW5lbFBhcmFtLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKIAgofQ29uZmlnRGF0YU9wZXJhdGlvbmFsUGFu\r\n            ZWxQYXJhbRIKCgJJRBgCIAEoBRI9CgdSZWRNYXJrGAMgASgOMiwuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxSZWRtYXJrVHlwZRIUCgxSZWRN\r\n            YXJrUGFyYW0YBCADKAUSQwoKUGFuZWxDbG9zZRgFIAEoDjIvLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLk9wZXJhdGlvbmFsUGFuZWxDbG9zZVR5cGUSPwoIVGlt\r\n            ZVNob3cYBiABKA4yLS5CbGFja0phY2suQ29uZmlnRGF0YS5PcGVyYXRpb25h\r\n            bFRpbWVTaG93VHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOperationalPanelParam), ConfigDataOperationalPanelParam.Parser, new string[5] { "ID", "RedMark", "RedMarkParam", "PanelClose", "TimeShow" }, null, null, null)
		}));
	}
}
