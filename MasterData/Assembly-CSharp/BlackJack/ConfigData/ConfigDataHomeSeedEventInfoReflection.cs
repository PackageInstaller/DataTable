using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeSeedEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeSeedEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhSG9tZVNlZWRFdmVudEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIv8BChtDb25maWdEYXRhSG9tZVNlZWRFdmVudEluZm8S\n            CgoCSUQYAiABKAUSOgoJRXZlbnRUeXBlGAMgASgOMicuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuSG9tZVNlZWRFdmVudFR5cGUSEgoKUHJvZHVjZUZpeBgEIAEo\n            BRIaChJTdGFydFRpbWVSYW5nZUxlZnQYBSABKAUSGwoTU3RhcnRUaW1lUmFu\n            Z2VSaWdodBgGIAEoBRIYChBFbmRUaW1lUmFuZ2VMZWZ0GAcgASgFEhkKEUVu\n            ZFRpbWVSYW5nZVJpZ2h0GAggASgFEhYKDkV2ZW50U3BpbmVQYXRoGAkgASgJ\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeSeedEventInfo), ConfigDataHomeSeedEventInfo.Parser, new string[8] { "ID", "EventType", "ProduceFix", "StartTimeRangeLeft", "StartTimeRangeRight", "EndTimeRangeLeft", "EndTimeRangeRight", "EventSpinePath" }, null, null, null)
		}));
	}
}
