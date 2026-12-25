using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterPropertyQualityReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterPropertyQualityReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2hhcmFjdGVyUHJvcGVydHlRdWFsaXR5LnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKJAQoiQ29uZmlnRGF0YUNoYXJhY3RlclBy\r\n            b3BlcnR5UXVhbGl0eRIKCgJJRBgCIAEoBRJJChRDaGFyYWN0ZXJQcm9wZXJ0\r\n            eVF1YRgDIAMoCzIrLkJsYWNrSmFjay5Db25maWdEYXRhLkNoYXJhY3RlclBy\r\n            b3BlcnR5SW5mbxIMCgRTb3J0GAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterPropertyQuality), ConfigDataCharacterPropertyQuality.Parser, new string[3] { "ID", "CharacterPropertyQua", "Sort" }, null, null, null)
		}));
	}
}
