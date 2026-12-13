using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectMatchPunishInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectMatchPunishInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhU0JTZWN0TWF0Y2hQdW5pc2hJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJECh9Db25maWdEYXRhU0JTZWN0TWF0Y2hQdW5p\n            c2hJbmZvEgoKAklEGAIgASgFEhUKDU1hdGNoQ29vbERvd24YAyABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectMatchPunishInfo), ConfigDataSBSectMatchPunishInfo.Parser, new string[2] { "ID", "MatchCoolDown" }, null, null, null)
		}));
	}
}
