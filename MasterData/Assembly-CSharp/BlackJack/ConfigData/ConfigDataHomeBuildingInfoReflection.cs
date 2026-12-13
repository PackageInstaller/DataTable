using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeBuildingInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeBuildingInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhSG9tZUJ1aWxkaW5nSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8izQEKGkNvbmZpZ0RhdGFIb21lQnVpbGRpbmdJbmZvEgoK\n            AklEGAIgASgFEjwKDEJ1aWxkaW5nVHlwZRgDIAEoDjImLkJsYWNrSmFjay5D\n            b25maWdEYXRhLkhvbWVCdWlsZGluZ1R5cGUSEQoJSW5pdExldmVsGAQgASgF\n            EhoKEkJ1aWxkaW5nRGVzY1N0cktleRgFIAEoCRIaChJCdWlsZGluZ05hbWVT\n            dHJLZXkYBiABKAkSGgoSRnVuY3Rpb25OYW1lU3RyS2V5GAcgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeBuildingInfo), ConfigDataHomeBuildingInfo.Parser, new string[6] { "ID", "BuildingType", "InitLevel", "BuildingDescStrKey", "BuildingNameStrKey", "FunctionNameStrKey" }, null, null, null)
		}));
	}
}
