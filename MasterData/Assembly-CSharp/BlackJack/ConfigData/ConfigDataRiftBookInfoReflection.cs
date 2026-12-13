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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhUmlmdEJvb2tJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byLiAQoWQ29uZmlnRGF0YVJpZnRCb29rSW5mbxIKCgJJRBgCIAEo\n            BRIQCghDaGFwdGVycxgDIAMoBRIUCgxIYXJkQ2hhcHRlcnMYBCADKAUSFAoM\n            UmVhbENoYXB0ZXJzGAUgAygFEhEKCUxvZ29JbWFnZRgGIAEoCRIVCg1Mb2dv\n            RGFya0ltYWdlGAcgASgJEhQKDEN1dEluVmlkZW9JRBgIIAEoBRIRCglNYXNr\n            SW1hZ2UYCSABKAkSFwoPSm91cm5leUljb25QYXRoGAogASgJEhIKCk5hbWVT\n            dHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftBookInfo), ConfigDataRiftBookInfo.Parser, new string[10] { "ID", "Chapters", "HardChapters", "RealChapters", "LogoImage", "LogoDarkImage", "CutInVideoID", "MaskImage", "JourneyIconPath", "NameStrKey" }, null, null, null)
		}));
	}
}
