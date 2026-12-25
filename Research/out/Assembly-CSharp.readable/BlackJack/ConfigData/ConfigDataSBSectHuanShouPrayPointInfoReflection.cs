using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouPrayPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouPrayPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU0JTZWN0SHVhblNob3VQcmF5UG9pbnRJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byK3AQolQ29uZmlnRGF0YVNCU2VjdEh1\r\n            YW5TaG91UHJheVBvaW50SW5mbxIKCgJJRBgCIAEoBRIQCghTZWFzb25JZBgD\r\n            IAEoBRINCgVJbWFnZRgEIAEoCRI0CgxQcm9kdWNlSXRlbXMYBSADKAsyHi5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5JdGVtSW5mbxIXCg9VbmxvY2tTZWN0TGV2\r\n            ZWwYBiABKAUSEgoKTmFtZVN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouPrayPointInfo), ConfigDataSBSectHuanShouPrayPointInfo.Parser, new string[6] { "ID", "SeasonId", "Image", "ProduceItems", "UnlockSectLevel", "NameStrKey" }, null, null, null)
		}));
	}
}
