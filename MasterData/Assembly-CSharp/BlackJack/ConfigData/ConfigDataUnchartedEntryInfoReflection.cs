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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhVW5jaGFydGVkRW50cnlJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byKuAgocQ29uZmlnRGF0YVVuY2hhcnRlZEVudHJ5SW5m\n            bxIKCgJJRBgCIAEoBRIRCglTb3J0T3JkZXIYAyABKAUSNwoJRW50cnlUeXBl\n            GAQgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU2VjcmV0c1RvcFR5cGUS\n            EgoKUHJlZmFiUGF0aBgFIAEoCRI3CghDb3B5VHlwZRgGIAEoDjIlLkJsYWNr\n            SmFjay5Db25maWdEYXRhLlNlY3JldHNDb3B5VHlwZRIRCglTZWNyZXRzSWQY\n            ByABKAUSGAoQQWN0aXZpdHlCdXR0b25JZBgIIAEoBRI8CgxHYW1lRnVuY1R5\n            cGUYCSABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5HYW1lRnVuY3Rpb25U\n            eXBlYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnchartedEntryInfo), ConfigDataUnchartedEntryInfo.Parser, new string[8] { "ID", "SortOrder", "EntryType", "PrefabPath", "CopyType", "SecretsId", "ActivityButtonId", "GameFuncType" }, null, null, null)
		}));
	}
}
