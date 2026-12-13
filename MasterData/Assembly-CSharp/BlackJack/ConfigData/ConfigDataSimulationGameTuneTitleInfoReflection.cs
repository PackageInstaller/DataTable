using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameTuneTitleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameTuneTitleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVUdW5lVGl0bGVJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKZAwolQ29uZmlnRGF0YVNpbXVsYXRp\n            b25HYW1lVHVuZVRpdGxlSW5mbxIKCgJJRBgCIAEoBRI3CgtVbmxvY2tDb25k\n            cxgDIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRhLlNHVW5Mb2NrQ29uZBIM\n            CgRTb3J0GAQgASgFEhYKDkZhbWVQb2ludHNCYXNlGAUgASgFEg0KBVZvaWNl\n            GAYgASgJEjMKCVNob3dDb25kcxgHIAMoCzIgLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlNHU2hvd0NvbmQSDAoESWNvbhgIIAEoCRIRCglUb3RhbFRpbWUYCSAB\n            KAUSEQoJV29yZFNwZWVkGAogASgFEhEKCUFuaW1hdGlvbhgLIAEoCRISCgpO\n            YW1lU3RyS2V5GAwgASgJEhIKCldvcmRTdHJLZXkYDSABKAkSGgoSU2hvd0Nv\n            bmQxTXNnU3RyS2V5GA4gASgJEhoKElNob3dDb25kMk1zZ1N0cktleRgPIAEo\n            CRIaChJJbnRyb2R1Y3Rpb25TdHJLZXkYECABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameTuneTitleInfo), ConfigDataSimulationGameTuneTitleInfo.Parser, new string[15]
			{
				"ID", "UnlockConds", "Sort", "FamePointsBase", "Voice", "ShowConds", "Icon", "TotalTime", "WordSpeed", "Animation",
				"NameStrKey", "WordStrKey", "ShowCond1MsgStrKey", "ShowCond2MsgStrKey", "IntroductionStrKey"
			}, null, null, null)
		}));
	}
}
