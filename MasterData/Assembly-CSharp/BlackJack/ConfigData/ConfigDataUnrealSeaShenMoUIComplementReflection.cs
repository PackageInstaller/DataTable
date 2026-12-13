using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaShenMoUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaShenMoUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhVW5yZWFsU2VhU2hlbk1vVUlDb21wbGVtZW50LnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKKAgolQ29uZmlnRGF0YVVucmVhbFNl\n            YVNoZW5Nb1VJQ29tcGxlbWVudBIKCgJJRBgCIAEoBRISCgpUaW1lTGluZUlE\n            GAMgASgFEiYKHlNjcmVlblNwYWNlRGlzc29sdmVTZXR0aW5nUGF0aBgEIAEo\n            CRI4CglBY3Rvckxpc3QYBSADKAsyJS5CbGFja0phY2suQ29uZmlnRGF0YS5T\n            aGVuTW9BY3RvckluZm8SGAoQQ2hhcnB0ZXJEZXNjTmFtZRgGIAEoCRIgChhD\n            aGFycHRlckRlc2NBcHBlYXJGeFBhdGgYByABKAkSIwobQ2hhcnB0ZXJEZXNj\n            RGlzYXBwZWFyRnhQYXRoGAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaShenMoUIComplement), ConfigDataUnrealSeaShenMoUIComplement.Parser, new string[7] { "ID", "TimeLineID", "ScreenSpaceDissolveSettingPath", "ActorList", "CharpterDescName", "CharpterDescAppearFxPath", "CharpterDescDisappearFxPath" }, null, null, null)
		}));
	}
}
