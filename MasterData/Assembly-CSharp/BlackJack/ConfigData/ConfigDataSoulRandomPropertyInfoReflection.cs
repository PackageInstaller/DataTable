using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulRandomPropertyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulRandomPropertyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU291bFJhbmRvbVByb3BlcnR5SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8i3AEKIENvbmZpZ0RhdGFTb3VsUmFuZG9tUHJv\r\n            cGVydHlJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSWQYAyABKAUSEAoIU3Vi\r\n            R3JvdXAYBCABKAUSNgoKUHJvcGVydHlJZBgFIAEoDjIiLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLlByb3BlcnRpZXNJZBIVCg1Qcm9wZXJ0eVZhbHVlGAYgASgF\r\n            Eg4KBldlaWdodBgHIAEoBRIcChRBZ2dyZWdhdGVQcm9iYWJpbGl0eRgIIAEo\r\n            BRIMCgRJY29uGAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulRandomPropertyInfo), ConfigDataSoulRandomPropertyInfo.Parser, new string[8] { "ID", "GroupId", "SubGroup", "PropertyId", "PropertyValue", "Weight", "AggregateProbability", "Icon" }, null, null, null)
		}));
	}
}
