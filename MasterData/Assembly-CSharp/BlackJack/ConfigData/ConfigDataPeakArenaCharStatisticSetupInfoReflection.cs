using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaCharStatisticSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaCharStatisticSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhUGVha0FyZW5hQ2hhclN0YXRpc3RpY1NldHVwSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imgMKKUNvbmZpZ0RhdGFQZWFr\r\n            QXJlbmFDaGFyU3RhdGlzdGljU2V0dXBJbmZvEgoKAklEGAIgASgFEhMKC0F0\r\n            dGFja0NoYXJzGAMgAygFEhgKEEF0dGFja0VsaXRlVGFza3MYBCADKAUSGgoS\r\n            QXR0YWNrQmxvb2RHcm91cElkGAUgASgFEhMKC0RlZmVuZENoYXJzGAYgAygF\r\n            EhgKEERlZmVuZEVsaXRlVGFza3MYByADKAUSGgoSRGVmZW5kQmxvb2RHcm91\r\n            cElkGAggASgFEg8KB0hwQ2hhcnMYCSADKAUSFAoMSHBFbGl0ZVRhc2tzGAog\r\n            AygFEhYKDkhwQmxvb2RHcm91cElkGAsgASgFEhQKDFdhcnJpb3JDaGFycxgM\r\n            IAMoBRIZChFXYXJyaW9yRWxpdGVUYXNrcxgNIAMoBRIbChNXYXJyaW9yQmxv\r\n            b2RHcm91cElkGA4gASgFEhUKDUVsaXRlU3RhcnREYW4YDyABKAUSEgoKVGFn\r\n            U2xvdE51bRgQIAEoBRITCgtFbGl0ZUl0ZW1JZBgRIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaCharStatisticSetupInfo), ConfigDataPeakArenaCharStatisticSetupInfo.Parser, new string[16]
			{
				"ID", "AttackChars", "AttackEliteTasks", "AttackBloodGroupId", "DefendChars", "DefendEliteTasks", "DefendBloodGroupId", "HpChars", "HpEliteTasks", "HpBloodGroupId",
				"WarriorChars", "WarriorEliteTasks", "WarriorBloodGroupId", "EliteStartDan", "TagSlotNum", "EliteItemId"
			}, null, null, null)
		}));
	}
}
