using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBgmSongInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBgmSongInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhQmdtU29uZ0luZm8ucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvIqMBChVDb25maWdEYXRhQmdtU29uZ0luZm8SCgoCSUQYAiABKAUS\r\n            EAoITXVzaWNSZXMYAyABKAkSDgoGSXNGcmVlGAQgASgIEhIKCk5hbWVMb2NL\r\n            ZXkYBSABKAkSGAoQRGV0YWlsQ29tcG9zZUxvYxgGIAEoCRIXCg9EZXRhaWxT\r\n            aW5nZXJMb2MYByABKAkSFQoNRGV0YWlsSGVyb0xvYxgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBgmSongInfo), ConfigDataBgmSongInfo.Parser, new string[7] { "ID", "MusicRes", "IsFree", "NameLocKey", "DetailComposeLoc", "DetailSingerLoc", "DetailHeroLoc" }, null, null, null)
		}));
	}
}
