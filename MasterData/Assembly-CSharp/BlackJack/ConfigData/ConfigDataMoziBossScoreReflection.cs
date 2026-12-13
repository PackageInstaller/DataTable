using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziBossScoreReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziBossScoreReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhTW96aUJvc3NTY29yZS5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i1gIKF0NvbmZpZ0RhdGFNb3ppQm9zc1Njb3JlEgoKAklEGAIg\r\n            ASgFEhEKCUtpbGxTY29yZRgDIAEoBRIyCglUdXJuU2NvcmUYBCADKAsyHy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5UdXJuU2NvcmUSPgoPU2tpbGxDb3VudFNj\r\n            b3JlGAUgAygLMiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU2tpbGxDb3VudFNj\r\n            b3JlEkQKElN1cnZpdmFsQ291bnRTY29yZRgGIAMoCzIoLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLlN1cnZpdmFsQ291bnRTY29yZRISCgpSb3VuZFJhdGlvGAcg\r\n            ASgFEhEKCVR1cm5SYXRpbxgIIAEoBRIRCglUZWFtUmF0aW8YCSABKAUSEgoK\r\n            RGVhdGhSYXRpbxgKIAEoBRIUCgxFbmxhcmdlUmF0aW8YCyABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziBossScore), ConfigDataMoziBossScore.Parser, new string[10] { "ID", "KillScore", "TurnScore", "SkillCountScore", "SurvivalCountScore", "RoundRatio", "TurnRatio", "TeamRatio", "DeathRatio", "EnlargeRatio" }, null, null, null)
		}));
	}
}
