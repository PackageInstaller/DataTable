using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSortWeightInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSortWeightInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU291bFNvcnRXZWlnaHRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKPAQocQ29uZmlnRGF0YVNvdWxTb3J0V2VpZ2h0SW5m\r\n            bxIKCgJJRBgCIAEoBRIUCgxTdWl0R3JvdXBJZHMYAyADKAUSTQoTUHJvcGVy\r\n            dHlXZWlnaHRJbmZvcxgEIAMoCzIwLkJsYWNrSmFjay5Db25maWdEYXRhLlNv\r\n            dWxTb3J0UHJvcGVydHlXZWlnaHRJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSortWeightInfo), ConfigDataSoulSortWeightInfo.Parser, new string[3] { "ID", "SuitGroupIds", "PropertyWeightInfos" }, null, null, null)
		}));
	}
}
