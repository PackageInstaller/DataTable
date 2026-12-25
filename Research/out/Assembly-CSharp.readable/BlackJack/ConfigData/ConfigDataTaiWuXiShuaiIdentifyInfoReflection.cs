using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiIdentifyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiIdentifyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhVGFpV3VYaVNodWFpSWRlbnRpZnlJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLQAQoiQ29uZmlnRGF0YVRhaVd1WGlTaHVh\r\n            aUlkZW50aWZ5SW5mbxIKCgJJRBgCIAEoBRITCgtTb3VyY2VHcmFkZRgDIAEo\r\n            BRITCgtUYXJnZXRHcmFkZRgEIAEoBRJIChFUYXJnZXRDcmlja2V0VHlwZRgF\r\n            IAEoDjItLkJsYWNrSmFjay5Db25maWdEYXRhLlRhaVd1WGlTaHVhaUNyaWNr\r\n            ZXRUeXBlEhUKDUNvc3RJdGVtQ291bnQYBiABKAUSEwoLU3VjY2Vzc1JhdGUY\r\n            ByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiIdentifyInfo), ConfigDataTaiWuXiShuaiIdentifyInfo.Parser, new string[6] { "ID", "SourceGrade", "TargetGrade", "TargetCricketType", "CostItemCount", "SuccessRate" }, null, null, null)
		}));
	}
}
