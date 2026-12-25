using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEnclosureBufLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEnclosureBufLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRW5jbG9zdXJlQnVmTGV2ZWxJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKTAQofQ29uZmlnRGF0YUVuY2xvc3VyZUJ1Zkxl\r\n            dmVsSW5mbxIKCgJJRBgCIAEoBRIQCghCdWZmTGlzdBgDIAMoBRIMCgRJY29u\r\n            GAQgASgJEhQKDFVJRWZmZWN0UGF0aBgFIAEoCRIWCg5OYW1lRGVzY1N0cktl\r\n            eRgGIAEoCRIWCg5CdWZmRGVzY1N0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEnclosureBufLevelInfo), ConfigDataEnclosureBufLevelInfo.Parser, new string[6] { "ID", "BuffList", "Icon", "UIEffectPath", "NameDescStrKey", "BuffDescStrKey" }, null, null, null)
		}));
	}
}
