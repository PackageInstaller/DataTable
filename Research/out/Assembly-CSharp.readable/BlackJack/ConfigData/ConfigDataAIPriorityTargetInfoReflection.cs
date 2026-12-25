using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAIPriorityTargetInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAIPriorityTargetInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQUlQcmlvcml0eVRhcmdldEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIrMDCh5Db25maWdEYXRhQUlQcmlvcml0eVRhcmdl\r\n            dEluZm8SCgoCSUQYAiABKAUSOAoMQUlUYXJnZXRGbGFnGAMgASgOMiIuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQUlUYXJnZXRGbGFnEjwKDkZpZ2h0TG9naWNG\r\n            bGFnGAQgASgOMiQuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmlnaHRMb2dpY0Zs\r\n            YWcSMQoGR2VuZGVyGAUgAygOMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0\r\n            b3JHZW5kZXISMgoJQWN0b3JTaWduGAYgAygOMh8uQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuQWN0b3JTaWduEjAKBkV0aG5pYxgHIAMoDjIgLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkV0aG5pY1R5cGUSMAoGQ2FyZWVyGAggAygOMiAuQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEuQ2FyZWVyVHlwZRIwCgZDbGlxdWUYCSADKA4yIC5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5DbGlxdWVUeXBlEhAKCE1vdmVUeXBlGAog\r\n            ASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAIPriorityTargetInfo), ConfigDataAIPriorityTargetInfo.Parser, new string[9] { "ID", "AITargetFlag", "FightLogicFlag", "Gender", "ActorSign", "Ethnic", "Career", "Clique", "MoveType" }, null, null, null)
		}));
	}
}
