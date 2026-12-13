using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnchartedEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnchartedEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhVW5jaGFydGVkRW50cnlJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKuAgocQ29uZmlnRGF0YVVuY2hhcnRlZEVudHJ5SW5m\r\n            bxIKCgJJRBgCIAEoBRIRCglTb3J0T3JkZXIYAyABKAUSNwoJRW50cnlUeXBl\r\n            GAQgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU2VjcmV0c1RvcFR5cGUS\r\n            EgoKUHJlZmFiUGF0aBgFIAEoCRI3CghDb3B5VHlwZRgGIAEoDjIlLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLlNlY3JldHNDb3B5VHlwZRIRCglTZWNyZXRzSWQY\r\n            ByABKAUSGAoQQWN0aXZpdHlCdXR0b25JZBgIIAEoBRI8CgxHYW1lRnVuY1R5\r\n            cGUYCSABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5HYW1lRnVuY3Rpb25U\r\n            eXBlYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnchartedEntryInfo), ConfigDataUnchartedEntryInfo.Parser, new string[8] { "ID", "SortOrder", "EntryType", "PrefabPath", "CopyType", "SecretsId", "ActivityButtonId", "GameFuncType" }, null, null, null)
		}));
	}
}
