using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhWXVuU2hhbkVudHJ5SW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i3AEKGkNvbmZpZ0RhdGFZdW5TaGFuRW50cnlJbmZvEgoK\n            AklEGAIgASgFEhIKCkluaXRBY3RvcnMYAyADKAUSGgoSVW5sb2NrR3VhcmRF\n            dmVudElkGAQgASgFEiAKGFVubG9ja1JlZmluZURlbW9uRXZlbnRJZBgFIAEo\n            BRIUCgxDdXRJblZpZGVvSUQYBiABKAUSGQoRU3BCYWNrZ3JvdW5kTXVzaWMY\n            ByABKAkSGQoRU3BCR1VubG9ja0V2ZW50SWQYCCABKAUSFAoMRmlyc3RFdmVu\n            dElkGAkgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanEntryInfo), ConfigDataYunShanEntryInfo.Parser, new string[8] { "ID", "InitActors", "UnlockGuardEventId", "UnlockRefineDemonEventId", "CutInVideoID", "SpBackgroundMusic", "SpBGUnlockEventId", "FirstEventId" }, null, null, null)
		}));
	}
}
