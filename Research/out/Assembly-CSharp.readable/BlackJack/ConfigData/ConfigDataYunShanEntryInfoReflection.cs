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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhWXVuU2hhbkVudHJ5SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i3AEKGkNvbmZpZ0RhdGFZdW5TaGFuRW50cnlJbmZvEgoK\r\n            AklEGAIgASgFEhIKCkluaXRBY3RvcnMYAyADKAUSGgoSVW5sb2NrR3VhcmRF\r\n            dmVudElkGAQgASgFEiAKGFVubG9ja1JlZmluZURlbW9uRXZlbnRJZBgFIAEo\r\n            BRIUCgxDdXRJblZpZGVvSUQYBiABKAUSGQoRU3BCYWNrZ3JvdW5kTXVzaWMY\r\n            ByABKAkSGQoRU3BCR1VubG9ja0V2ZW50SWQYCCABKAUSFAoMRmlyc3RFdmVu\r\n            dElkGAkgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanEntryInfo), ConfigDataYunShanEntryInfo.Parser, new string[8] { "ID", "InitActors", "UnlockGuardEventId", "UnlockRefineDemonEventId", "CutInVideoID", "SpBackgroundMusic", "SpBGUnlockEventId", "FirstEventId" }, null, null, null)
		}));
	}
}
