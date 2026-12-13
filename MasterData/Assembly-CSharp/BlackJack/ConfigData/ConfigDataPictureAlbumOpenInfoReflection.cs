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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUGljdHVyZUFsYnVtT3BlbkluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqMCCh5Db25maWdEYXRhUGljdHVyZUFsYnVtT3Bl\r\n            bkluZm8SCgoCSUQYAiABKAUSDQoFSW1hZ2UYAyABKAkSFAoMUmVzb3VyY2VQ\r\n            YXRoGAQgASgJEkoKE09wZXJhdGlvbmFsQWN0aXZpdHkYBSADKAsyLS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5PcGVyYXRpb25hbEFjdGl2aXR5SW5mbxI6Cg1P\r\n            cGVuQ29uZGl0aW9uGAYgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29u\r\n            ZGl0aW9uSW5mbxIRCglTaGFyZU1haWwYByABKAUSDgoGU29ydElEGAggASgF\r\n            EhIKCk5hbWVTdHJLZXkYCSABKAkSEQoJRGVzU3RyS2V5GAogASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPictureAlbumOpenInfo), ConfigDataPictureAlbumOpenInfo.Parser, new string[9] { "ID", "Image", "ResourcePath", "OperationalActivity", "OpenCondition", "ShareMail", "SortID", "NameStrKey", "DesStrKey" }, null, null, null)
		}));
	}
}
