using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataShrineWordsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataShrineWordsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhU2hyaW5lV29yZHMucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvIpQCChVDb25maWdEYXRhU2hyaW5lV29yZHMSCgoCSUQYAiABKAUS\r\n            HAoUU3RhcnRUaXRsZVdvcmRTdHJLZXkYAyABKAkSHgoWU3RhcnRPcHRpb24x\r\n            V29yZFN0cktleRgEIAEoCRIeChZTdGFydE9wdGlvbjJXb3JkU3RyS2V5GAUg\r\n            ASgJEiMKG1N0YXJ0RW5kVGl0bGVXb3JkV29yZFN0cktleRgGIAEoCRIlCh1T\r\n            dGFydEVuZENvbmZpcm1Xb3JkV29yZFN0cktleRgHIAEoCRIfChdXb3JrVGl0\r\n            bGVXb3JkV29yZFN0cktleRgIIAEoCRIkChxHZXRSZXdhcmRUaXRsZVdvcmRX\r\n            b3JkU3RyS2V5GAkgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataShrineWords), ConfigDataShrineWords.Parser, new string[8] { "ID", "StartTitleWordStrKey", "StartOption1WordStrKey", "StartOption2WordStrKey", "StartEndTitleWordWordStrKey", "StartEndConfirmWordWordStrKey", "WorkTitleWordWordStrKey", "GetRewardTitleWordWordStrKey" }, null, null, null)
		}));
	}
}
