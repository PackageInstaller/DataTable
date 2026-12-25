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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVUdW5lVGl0bGVJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKNAwolQ29uZmlnRGF0YVNpbXVsYXRp\r\n            b25HYW1lVHVuZVRpdGxlSW5mbxIKCgJJRBgCIAEoBRI3CgtVbmxvY2tDb25k\r\n            cxgDIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRhLlNHVW5Mb2NrQ29uZBIM\r\n            CgRTb3J0GAQgASgFEhYKDkZhbWVQb2ludHNCYXNlGAUgASgFEhUKDVdvcmxk\r\n            Vm9pY2VJZHMYBiADKAUSMwoJU2hvd0NvbmRzGAcgAygLMiAuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuU0dTaG93Q29uZBIMCgRJY29uGAggASgJEhEKCVRvdGFs\r\n            VGltZRgJIAEoBRIRCglXb3JkU3BlZWQYCiABKAUSEQoJQW5pbWF0aW9uGAsg\r\n            ASgJEhIKCk5hbWVTdHJLZXkYDCABKAkSGgoSU2hvd0NvbmQxTXNnU3RyS2V5\r\n            GA0gASgJEhoKElNob3dDb25kMk1zZ1N0cktleRgOIAEoCRIaChJJbnRyb2R1\r\n            Y3Rpb25TdHJLZXkYDyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameTuneTitleInfo), ConfigDataSimulationGameTuneTitleInfo.Parser, new string[14]
			{
				"ID", "UnlockConds", "Sort", "FamePointsBase", "WorldVoiceIds", "ShowConds", "Icon", "TotalTime", "WordSpeed", "Animation",
				"NameStrKey", "ShowCond1MsgStrKey", "ShowCond2MsgStrKey", "IntroductionStrKey"
			}, null, null, null)
		}));
	}
}
