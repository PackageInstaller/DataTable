using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class MissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRvYmplY3QvbWlzc2lvbi5wcm90bxIMcHJvdG9fb2JqZWN0IjYKC1VzZXJN" + "aXNzaW9uEicKCG1pc3Npb25zGAEgAygLMhUucHJvdG9fb2JqZWN0Lk1pc3Np" + "b24ibwoHTWlzc2lvbhIKCgJpZBgBIAEoBBIOCgZTdGF0dXMYAiABKA0SDQoF" + "Y2ZnSWQYAyABKAUSDAoEQXJncxgEIAMoBRIrCgpjb25kaXRpb25zGAUgAygL" + "MhcucHJvdG9fb2JqZWN0LkNvbmRpdGlvbiJXCglDb25kaXRpb24SEwoLY29u" + "ZGl0aW9uSWQYASABKAUSEQoJdmFsdWVMaXN0GAIgAygDEhMKC2lzQ29tcGxl" + "dGVkGAMgASgIEg0KBXZhbHVlGAQgASgDInUKDU1pc3Npb25DbGllbnQSEgoK" + "c3lzdGVtVHlwZRgBIAEoBRIOCgZzdGF0dXMYAiABKA0SDQoFY2ZnSWQYAyAB" + "KAUSMQoKY29uZGl0aW9ucxgEIAMoCzIdLnByb3RvX29iamVjdC5Db25kaXRp" + "b25DbGllbnQiSgoPQ29uZGl0aW9uQ2xpZW50EhMKC2NvbmRpdGlvbklkGAEg" + "ASgFEhMKC2lzQ29tcGxldGVkGAMgASgIEg0KBXZhbHVlGAQgASgDKtcDCg5N" + "SVNTSU9OX1NZU1RFTRILCgdNU19OT05FEAASEAoMTVNfU0hPUF9PUEVOEAES" + "EQoNTVNfU0hPUF9DTE9TRRACEhMKD01TX1BST0RVQ1RfU0hPVxADEhIKDk1T" + "X1BST0RVQ1RfQlVZEAQSJQohTVNfVFJFQVNVUkVfQ0hFU1RfVElNRVNMT1Rf" + "VU5MT0NLEAUSIgoeTVNfTUlTU0lPTl9ST0xFX0JEX1NLSUxMX0dST1VQEAYS" + "GQoVTVNfTUlTU0lPTl9ERUNPUkFUSU9OEAcSEwoPTVNfVE9XRVJfVU5MT0NL" + "EAgSIwofTVNfTUlTU0lPTl9BQ0hJRVZFTUVOVF9DT01QTEVURRAJEhgKFE1T" + "X1RPV0VSX01BSU5fVU5MT0NLEAoSHAoYTVNfTUlTU0lPTl9PUEVOX0FDVElW" + "SVRZEAsSIwofTVNfTUlTU0lPTl9VTkxPQ0tfQUNUSVZJVFlfVEFTSxAMEiwK" + "KE1TX01JU1NJT05fVU5MT0NLX0FDVElWSVRZX1RBU0tfQ09NUExFVEUQDRIc" + "ChhNU19NSVNTSU9OX0ZVTkNUSU9OX09QRU4QDhIhCh1NU19NSVNTSU9OX0FD" + "VElWSVRZX0JQX1VOTE9DSxAPKj0KDk1JU1NJT05fU1RBVFVTEg0KCU1TX05P" + "Uk1BTBAAEgsKB01TX0lOSVQQARIPCgtNU19GSU5JU0hFRBACQhdaFXB4L3By" + "b3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
		{
			typeof(MISSION_SYSTEM),
			typeof(MISSION_STATUS)
		}, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(UserMission), UserMission.Parser, new string[1] { "Missions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Mission), Mission.Parser, new string[5] { "Id", "Status", "CfgId", "Args", "Conditions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Condition), Condition.Parser, new string[4] { "ConditionId", "ValueList", "IsCompleted", "Value" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MissionClient), MissionClient.Parser, new string[4] { "SystemType", "Status", "CfgId", "Conditions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConditionClient), ConditionClient.Parser, new string[3] { "ConditionId", "IsCompleted", "Value" }, null, null, null)
		}));
	}
}
