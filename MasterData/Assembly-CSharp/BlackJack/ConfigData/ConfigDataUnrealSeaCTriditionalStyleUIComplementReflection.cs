using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaCTriditionalStyleUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaCTriditionalStyleUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjZDb25maWdEYXRhVW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVVSUNvbXBs\r\n            ZW1lbnQucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBl\r\n            RGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrMBCjBDb25maWdE\r\n            YXRhVW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVVSUNvbXBsZW1lbnQSCgoC\r\n            SUQYAiABKAUSEQoJRHVtbXlOYW1lGAMgASgJEhcKD0NoYXJhY3RlcklkTGlz\r\n            dBgEIAMoBRISCgpUaW1lTGluZUlEGAUgASgFEhoKEk1hcFBvaW50TmFtZVN0\r\n            cktleRgGIAEoCRIXCg9TdHJveURlc2NTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaCTriditionalStyleUIComplement), ConfigDataUnrealSeaCTriditionalStyleUIComplement.Parser, new string[6] { "ID", "DummyName", "CharacterIdList", "TimeLineID", "MapPointNameStrKey", "StroyDescStrKey" }, null, null, null)
		}));
	}
}
