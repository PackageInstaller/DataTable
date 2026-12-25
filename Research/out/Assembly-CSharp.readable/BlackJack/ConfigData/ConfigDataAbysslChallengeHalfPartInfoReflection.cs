using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeHalfPartInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeHalfPartInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlSGFsZlBhcnRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byLfAgolQ29uZmlnRGF0YUFieXNzbENo\r\n            YWxsZW5nZUhhbGZQYXJ0SW5mbxIKCgJJRBgCIAEoBRITCgtJc0ZpcnN0SGFs\r\n            ZhgDIAEoCBIeChZGaXJzdEhhbGZCYXR0bGVHcm91cElkGAQgASgFEiQKHEZp\r\n            cnN0SGFsZlJhbmRvbUVmZmVjdEdyb3VwSWQYBSABKAUSGwoTRmlyc3RIYWxm\r\n            UGFzc0Ryb3BJZBgGIAEoBRIbChNTZWNvbmRIYWxmQmF0dGxlSWRzGAcgAygF\r\n            Eh4KFlNlY29uZEhhbGZGb3JtYXRpb25NYXgYCCABKAUSGQoRU2Vjb25kSGFs\r\n            ZlNpZ25OdW0YCSABKAUSGwoTU2Vjb25kSGFsZkNhcnJlck51bRgKIAEoBRId\r\n            ChVTZWNvbmRIYWxmUG9zRWZmZWN0SWQYCyABKAUSHgoWRmlyc3RIYWxmQnVm\r\n            RGVzY1N0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeHalfPartInfo), ConfigDataAbysslChallengeHalfPartInfo.Parser, new string[11]
			{
				"ID", "IsFirstHalf", "FirstHalfBattleGroupId", "FirstHalfRandomEffectGroupId", "FirstHalfPassDropId", "SecondHalfBattleIds", "SecondHalfFormationMax", "SecondHalfSignNum", "SecondHalfCarrerNum", "SecondHalfPosEffectId",
				"FirstHalfBufDescStrKey"
			}, null, null, null)
		}));
	}
}
