using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiZhanJiWaypointReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiZhanJiWaypointReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhVGlhbkRpWmhhbkppV2F5cG9pbnQucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqoBCh5Db25maWdEYXRhVGlhbkRpWmhhbkppV2F5\r\n            cG9pbnQSCgoCSUQYAiABKAUSSAoMV2F5cG9pbnRUeXBlGAMgASgOMjIuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuVGlhbkRpWmhhbkppV2F5cG9pbnRUeXBlRW51\r\n            bRILCgNOcGMYBCABKAkSDwoHU2NlbmVJRBgFIAEoBRIUCgxUcmFuc2ZlclRv\r\n            SUQYBiABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiZhanJiWaypoint), ConfigDataTianDiZhanJiWaypoint.Parser, new string[5] { "ID", "WaypointType", "Npc", "SceneID", "TransferToID" }, null, null, null)
		}));
	}
}
