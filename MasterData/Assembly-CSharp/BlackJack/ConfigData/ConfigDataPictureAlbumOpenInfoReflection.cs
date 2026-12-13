using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPictureAlbumOpenInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPictureAlbumOpenInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhUGljdHVyZUFsYnVtT3BlbkluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIqMCCh5Db25maWdEYXRhUGljdHVyZUFsYnVtT3Bl\n            bkluZm8SCgoCSUQYAiABKAUSDQoFSW1hZ2UYAyABKAkSFAoMUmVzb3VyY2VQ\n            YXRoGAQgASgJEkoKE09wZXJhdGlvbmFsQWN0aXZpdHkYBSADKAsyLS5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5PcGVyYXRpb25hbEFjdGl2aXR5SW5mbxI6Cg1P\n            cGVuQ29uZGl0aW9uGAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29u\n            ZGl0aW9uSW5mbxIRCglTaGFyZU1haWwYByABKAUSDgoGU29ydElEGAggASgF\n            EhIKCk5hbWVTdHJLZXkYCSABKAkSEQoJRGVzU3RyS2V5GAogASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPictureAlbumOpenInfo), ConfigDataPictureAlbumOpenInfo.Parser, new string[9] { "ID", "Image", "ResourcePath", "OperationalActivity", "OpenCondition", "ShareMail", "SortID", "NameStrKey", "DesStrKey" }, null, null, null)
		}));
	}
}
