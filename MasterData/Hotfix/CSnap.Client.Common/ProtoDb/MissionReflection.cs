using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class MissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChBkYi9taXNzaW9uLnByb3RvEghwcm90b19kYiLxAQoLVXNlck1pc3Npb24S" + "IwoIbWlzc2lvbnMYASADKAsyES5wcm90b19kYi5NaXNzaW9uElMKF3N5c3Rl" + "bUlkQ29uZElkTWlzc0lkTWFwGAIgAygLMjIucHJvdG9fZGIuVXNlck1pc3Np" + "b24uU3lzdGVtSWRDb25kSWRNaXNzSWRNYXBFbnRyeRIPCgd2ZXJzaW9uGAMg" + "ASgFGlcKHFN5c3RlbUlkQ29uZElkTWlzc0lkTWFwRW50cnkSCwoDa2V5GAEg" + "ASgFEiYKBXZhbHVlGAIgASgLMhcucHJvdG9fZGIuY29uZElkMk1pc3NJZDoC" + "OAEijgEKDWNvbmRJZDJNaXNzSWQSRQoPY29uZElkTWlzc0lkTWFwGAEgAygL" + "MiwucHJvdG9fZGIuY29uZElkMk1pc3NJZC5Db25kSWRNaXNzSWRNYXBFbnRy" + "eRo2ChRDb25kSWRNaXNzSWRNYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFs" + "dWUYAiABKAQ6AjgBIpoBCgdNaXNzaW9uEgoKAmlkGAEgASgEEg4KBnN0YXR1" + "cxgCIAEoDRINCgVjZmdJZBgDIAEoBRIMCgRhcmdzGAQgAygFEicKCmNvbmRp" + "dGlvbnMYBSADKAsyEy5wcm90b19kYi5Db25kaXRpb24SLQoNY29uZGl0aW9u" + "c0NmZxgGIAMoCzIWLnByb3RvX2RiLkNvbmRpdGlvbkNmZyIeCgxDb25kaXRp" + "b25DZmcSDgoGcGFyYW1zGAEgAygFIlcKCUNvbmRpdGlvbhITCgtjb25kaXRp" + "b25JZBgBIAEoBRIRCgl2YWx1ZUxpc3QYAiADKAMSEwoLaXNDb21wbGV0ZWQY" + "AyABKAgSDQoFdmFsdWUYBCABKANCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnBy" + "b3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(UserMission), UserMission.Parser, new string[3] { "Missions", "SystemIdCondIdMissIdMap", "Version" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(condId2MissId), condId2MissId.Parser, new string[1] { "CondIdMissIdMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(Mission), Mission.Parser, new string[6] { "Id", "Status", "CfgId", "Args", "Conditions", "ConditionsCfg" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConditionCfg), ConditionCfg.Parser, new string[1] { "Params" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Condition), Condition.Parser, new string[4] { "ConditionId", "ValueList", "IsCompleted", "Value" }, null, null, null)
		}));
	}
}
