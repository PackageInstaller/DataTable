using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUserGuideStepReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUserGuideStepReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhVXNlckd1aWRlU3RlcC5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8ikwQKF0NvbmZpZ0RhdGFVc2VyR3VpZGVTdGVwEgoKAklEGAIg\n            ASgFEhkKEUJyYW5jaEdyb3VwSWRMaXN0GAMgAygFEj8KC1RyaWdnZXJUeXBl\n            GAQgASgOMiouQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVXNlckd1aWRlVHJpZ2dl\n            clR5cGUSGAoQVHJpZ2dlclBhcmFtTGlzdBgFIAMoCRJRChRUcmlnZ2VyQ29u\n            ZGl0aW9uTGlzdBgGIAMoCzIzLkJsYWNrSmFjay5Db25maWdEYXRhLlVzZXJH\n            dWlkZVRyaWdnZXJDb25kaXRpb25JbmZvEksKEVRyaWdnZXJBY3Rpb25UeXBl\n            GAcgASgOMjAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVXNlckd1aWRlVHJpZ2dl\n            ckFjdGlvblR5cGUSHgoWVHJpZ2dlckFjdGlvblBhcmFtTGlzdBgIIAMoCRJa\n            Ch1UcmlnZ2VySW50ZXJydXB0Q29uZGl0aW9uTGlzdBgJIAMoCzIzLkJsYWNr\n            SmFjay5Db25maWdEYXRhLlVzZXJHdWlkZVRyaWdnZXJDb25kaXRpb25JbmZv\n            EiMKG0FjdGlvblN0YXJ0Q2hlY2tFdmVudElkTGlzdBgKIAMoBRIhChlBY3Rp\n            b25FbmRDaGVja0V2ZW50SWRMaXN0GAsgAygFEhIKCkRlc2NTdHJLZXkYDCAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUserGuideStep), ConfigDataUserGuideStep.Parser, new string[11]
			{
				"ID", "BranchGroupIdList", "TriggerType", "TriggerParamList", "TriggerConditionList", "TriggerActionType", "TriggerActionParamList", "TriggerInterruptConditionList", "ActionStartCheckEventIdList", "ActionEndCheckEventIdList",
				"DescStrKey"
			}, null, null, null)
		}));
	}
}
