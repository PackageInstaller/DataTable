using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhWXVuU2hhbkV2ZW50SW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i/QIKGkNvbmZpZ0RhdGFZdW5TaGFuRXZlbnRJbmZvEgoK\n            AklEGAIgASgFEhMKC1ByZUV2ZW50SWRzGAMgAygFEhgKEERpc2FwcGVyRXZl\n            bnRJZHMYBCADKAUSDAoEQXJlYRgFIAEoBRJCCgtUcmlnZ2VyVHlwZRgGIAEo\n            DjItLkJsYWNrSmFjay5Db25maWdEYXRhLll1blNoYW5FdmVudFRyaWdnZXJU\n            eXBlEg0KBVBhcmFtGAcgASgFEhIKCklzUHJvZ3Jlc3MYCCABKAgSEAoISXNN\n            YXN0ZXIYCSABKAgSCwoDRXhwGAogASgFEg4KBlJld2FyZBgLIAEoBRISCgpK\n            b2luQ2hhcklkGAwgASgFEhIKClF1aXRDaGFySWQYDSABKAUSFgoORGlhbG9n\n            QmVmb3JlSWQYDiABKAUSFQoNRGlhbG9nQWZ0ZXJJZBgPIAEoBRIVCg1CdWJi\n            bGVSZXNQYXRoGBAgASgJEhIKCk5hbWVTdHJLZXkYESABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanEventInfo), ConfigDataYunShanEventInfo.Parser, new string[16]
			{
				"ID", "PreEventIds", "DisapperEventIds", "Area", "TriggerType", "Param", "IsProgress", "IsMaster", "Exp", "Reward",
				"JoinCharId", "QuitCharId", "DialogBeforeId", "DialogAfterId", "BubbleResPath", "NameStrKey"
			}, null, null, null)
		}));
	}
}
