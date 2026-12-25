using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaXiYouShowReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaXiYouShowReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhVW5yZWFsU2VhWGlZb3VTaG93LnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLeAQocQ29uZmlnRGF0YVVucmVhbFNlYVhpWW91U2hv\r\n            dxIKCgJJRBgCIAEoBRI2CgtTZWN0aW9uU2hvdxgDIAMoCzIhLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlNlY3Rpb25TaG93EhEKCVNob3dJdGVtcxgEIAMoBRIW\r\n            Cg5TaG93U3BpbmVBc3NldBgFIAEoCRIRCglTaG93QXNzZXQYBiABKAkSFAoM\r\n            Q29udGVudFNvdW5kGAcgASgJEg8KB0JHU3RhdGUYCCABKAkSFQoNQ29udGVu\r\n            dFN0cktleRgJIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaXiYouShow), ConfigDataUnrealSeaXiYouShow.Parser, new string[8] { "ID", "SectionShow", "ShowItems", "ShowSpineAsset", "ShowAsset", "ContentSound", "BGState", "ContentStrKey" }, null, null, null)
		}));
	}
}
