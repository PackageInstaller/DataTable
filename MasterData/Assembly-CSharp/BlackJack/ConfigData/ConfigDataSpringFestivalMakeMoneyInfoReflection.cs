using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpringFestivalMakeMoneyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpringFestivalMakeMoneyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU3ByaW5nRmVzdGl2YWxNYWtlTW9uZXlJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKWAQolQ29uZmlnRGF0YVNwcmluZ0Zl\n            c3RpdmFsTWFrZU1vbmV5SW5mbxIKCgJJRBgCIAEoBRI/ChdNb25zdGVyc0tp\n            bGxlZExpbWl0SW5mbxgDIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLklk\n            MkNvdW50EhAKCE1heFNjb3JlGAQgASgFEg4KBlJld2FyZBgFIAEoBWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpringFestivalMakeMoneyInfo), ConfigDataSpringFestivalMakeMoneyInfo.Parser, new string[4] { "ID", "MonstersKilledLimitInfo", "MaxScore", "Reward" }, null, null, null)
		}));
	}
}
