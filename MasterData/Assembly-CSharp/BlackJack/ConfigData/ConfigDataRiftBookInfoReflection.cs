using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftBookInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftBookInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhUmlmdEJvb2tJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLiAQoWQ29uZmlnRGF0YVJpZnRCb29rSW5mbxIKCgJJRBgCIAEo\r\n            BRIQCghDaGFwdGVycxgDIAMoBRIUCgxIYXJkQ2hhcHRlcnMYBCADKAUSFAoM\r\n            UmVhbENoYXB0ZXJzGAUgAygFEhEKCUxvZ29JbWFnZRgGIAEoCRIVCg1Mb2dv\r\n            RGFya0ltYWdlGAcgASgJEhQKDEN1dEluVmlkZW9JRBgIIAEoBRIRCglNYXNr\r\n            SW1hZ2UYCSABKAkSFwoPSm91cm5leUljb25QYXRoGAogASgJEhIKCk5hbWVT\r\n            dHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftBookInfo), ConfigDataRiftBookInfo.Parser, new string[10] { "ID", "Chapters", "HardChapters", "RealChapters", "LogoImage", "LogoDarkImage", "CutInVideoID", "MaskImage", "JourneyIconPath", "NameStrKey" }, null, null, null)
		}));
	}
}
