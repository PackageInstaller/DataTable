using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulStoneInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulStoneInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhU291bFN0b25lSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8imgMKF0NvbmZpZ0RhdGFTb3VsU3RvbmVJbmZvEgoKAklEGAIg\r\n            ASgFEh0KFVJhbmRvbVByb3BlcnR5R3JvdXBJZBgDIAEoBRJACg5CYXNlUHJv\r\n            cGVydGllcxgEIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1vblBy\r\n            b3BlcnR5SW5mbxIXCg9CYXNlR3Jvd0dyb3VwSWQYBSABKAUSEwoLU3VpdEdy\r\n            b3VwSWQYBiABKAUSNQoIU291bFR5cGUYByABKA4yIy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5Tb3VsU3RvbmVUeXBlEg0KBUdyb3VwGAggASgFEhIKClNvdWxO\r\n            YW1lSWQYCSABKAUSGQoRQ29tbW9uTWF0ZXJpYWxJZHMYCiADKAUSMQoHQ2Fy\r\n            ZWVycxgLIAMoDjIgLkJsYWNrSmFjay5Db25maWdEYXRhLkNhcmVlclR5cGUS\r\n            DAoESWNvbhgMIAEoCRIWCg5CYXNlVGVtcGxhdGVJZBgNIAEoBRIWCg5JdGVt\r\n            RGVzY1N0cktleRgOIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulStoneInfo), ConfigDataSoulStoneInfo.Parser, new string[13]
			{
				"ID", "RandomPropertyGroupId", "BaseProperties", "BaseGrowGroupId", "SuitGroupId", "SoulType", "Group", "SoulNameId", "CommonMaterialIds", "Careers",
				"Icon", "BaseTemplateId", "ItemDescStrKey"
			}, null, null, null)
		}));
	}
}
