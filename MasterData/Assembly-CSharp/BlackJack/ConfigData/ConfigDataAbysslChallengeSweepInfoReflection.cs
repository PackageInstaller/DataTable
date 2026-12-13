using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeSweepInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeSweepInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlU3dlZXBJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKCAgoiQ29uZmlnRGF0YUFieXNzbENoYWxs\r\n            ZW5nZVN3ZWVwSW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElkGAMgASgFEhMK\r\n            C1N0YWdlRGFtYWdlGAQgASgFEhAKCFN3ZWVwRXhwGAUgASgFEhMKC1N3ZWVw\r\n            RW5lcmd5GAYgASgFEjkKDVdlZWtEcm9wSW5mb3MYByADKAsyIi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5XZWVrRHJvcEluZm8SSAoUTUNhcmRXZWVrRXh0RHJv\r\n            cEluZm8YCCADKAsyKi5CbGFja0phY2suQ29uZmlnRGF0YS5NQ2FyZFdlZWtF\r\n            eHREcm9wSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeSweepInfo), ConfigDataAbysslChallengeSweepInfo.Parser, new string[7] { "ID", "GroupId", "StageDamage", "SweepExp", "SweepEnergy", "WeekDropInfos", "MCardWeekExtDropInfo" }, null, null, null)
		}));
	}
}
