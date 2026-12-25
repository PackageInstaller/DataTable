using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiJourneyMilestoneTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiJourneyMilestoneTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhVGlhbkRpSm91cm5leU1pbGVzdG9uZVR5cGVJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byK6AQooQ29uZmlnRGF0YVRpYW5E\r\n            aUpvdXJuZXlNaWxlc3RvbmVUeXBlSW5mbxIKCgJJRBgCIAEoBRIRCglJbnRQ\r\n            YXJhbXMYAyADKAUSDgoGVUlIaWRlGAQgASgFEhIKClVJTG9jYXRpb24YBSAB\r\n            KAUSMwoKRmlsdGVyVHlwZRgGIAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkJhZGdlVHlwZRIWCg5TaG93VGV4dFN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiJourneyMilestoneTypeInfo), ConfigDataTianDiJourneyMilestoneTypeInfo.Parser, new string[6] { "ID", "IntParams", "UIHide", "UILocation", "FilterType", "ShowTextStrKey" }, null, null, null)
		}));
	}
}
