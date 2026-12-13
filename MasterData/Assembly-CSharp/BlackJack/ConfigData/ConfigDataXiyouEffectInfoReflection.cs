using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhWGl5b3VFZmZlY3RJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKQAQoZQ29uZmlnRGF0YVhpeW91RWZmZWN0SW5mbxIKCgJJ\r\n            RBgCIAEoBRI3CghGdW5jVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLlhpeW91RWZmZWN0VHlwZRIKCgJQMRgEIAEoBRIKCgJQMhgFIAEoBRIK\r\n            CgJQMxgGIAEoBRIKCgJQNBgHIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouEffectInfo), ConfigDataXiyouEffectInfo.Parser, new string[6] { "ID", "FuncType", "P1", "P2", "P3", "P4" }, null, null, null)
		}));
	}
}
