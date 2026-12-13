using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouChooseEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouChooseEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhWGl5b3VDaG9vc2VFdmVudEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqEBCh5Db25maWdEYXRhWGl5b3VDaG9vc2VFdmVu\r\n            dEluZm8SCgoCSUQYAiABKAUSFwoPWGl5b3VFZmZlY3RMaXN0GAMgAygFEhIK\r\n            CkJhY2tncm91bmQYBCABKAkSDgoGQmdQb3NYGAUgASgFEg4KBkJnUG9zWRgG\r\n            IAEoBRISCgpOYW1lU3RyS2V5GAcgASgJEhIKCkRlc2NTdHJLZXkYCCABKAli\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouChooseEventInfo), ConfigDataXiyouChooseEventInfo.Parser, new string[7] { "ID", "XiyouEffectList", "Background", "BgPosX", "BgPosY", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
