using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouWayPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouWayPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhWGl5b3VXYXlQb2ludEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIp4BChtDb25maWdEYXRhWGl5b3VXYXlQb2ludEluZm8S\n            CgoCSUQYAiABKAUSNQoEVHlwZRgDIAEoDjInLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlhpeW91V2F5UG9pbnRUeXBlEg0KBUV2ZW50GAQgASgFEhkKEU11dHVh\n            bFBvaW50SWRMaXN0GAUgAygFEhIKCkRlc2NTdHJLZXkYBiABKAliBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouWayPointInfo), ConfigDataXiyouWayPointInfo.Parser, new string[5] { "ID", "Type", "Event", "MutualPointIdList", "DescStrKey" }, null, null, null)
		}));
	}
}
