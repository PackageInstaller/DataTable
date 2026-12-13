using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWordsAuspiciousCoupletsInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWordsAuspiciousCoupletsInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhV29yZHNBdXNwaWNpb3VzQ291cGxldHNJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLRAgolQ29uZmlnRGF0YVdvcmRzQXVz\n            cGljaW91c0NvdXBsZXRzSW5mbxIKCgJJRBgCIAEoBRI1CglUb3BTY3JvbGwY\n            AyADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0YS5Xb3JkRmlsbEluZm8SGAoQ\n            VG9wU2Nyb2xsQ29udGVudBgEIAMoBRI3CgtSaWdodFNjcm9sbBgFIAMoCzIi\n            LkJsYWNrSmFjay5Db25maWdEYXRhLldvcmRGaWxsSW5mbxIaChJSaWdodFNj\n            cm9sbENvbnRlbnQYBiADKAUSNgoKTGVmdFNjcm9sbBgHIAMoCzIiLkJsYWNr\n            SmFjay5Db25maWdEYXRhLldvcmRGaWxsSW5mbxIZChFMZWZ0U2Nyb2xsQ29u\n            dGVudBgIIAMoBRIOCgZSZXdhcmQYCSABKAUSEwoLUHJlQ291cGxldHMYCiAB\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWordsAuspiciousCoupletsInfo), ConfigDataWordsAuspiciousCoupletsInfo.Parser, new string[9] { "ID", "TopScroll", "TopScrollContent", "RightScroll", "RightScrollContent", "LeftScroll", "LeftScrollContent", "Reward", "PreCouplets" }, null, null, null)
		}));
	}
}
