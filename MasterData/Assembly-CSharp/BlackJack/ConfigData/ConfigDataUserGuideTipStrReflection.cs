using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUserGuideTipStrReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUserGuideTipStrReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhVXNlckd1aWRlVGlwU3RyLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byI7ChlDb25maWdEYXRhVXNlckd1aWRlVGlwU3RyEgoKAklE\r\n            GAIgASgFEhIKCkRlc2NTdHJLZXkYAyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUserGuideTipStr), ConfigDataUserGuideTipStr.Parser, new string[2] { "ID", "DescStrKey" }, null, null, null)
		}));
	}
}
