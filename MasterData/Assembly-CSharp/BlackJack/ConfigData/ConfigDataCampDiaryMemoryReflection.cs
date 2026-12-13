using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCampDiaryMemoryReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCampDiaryMemoryReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQ2FtcERpYXJ5TWVtb3J5LnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKLAQoZQ29uZmlnRGF0YUNhbXBEaWFyeU1lbW9yeRIKCgJJ\r\n            RBgCIAEoBRITCgtNYWluUm9sZUlkcxgDIAMoBRIPCgdIZXJvSWRzGAQgAygF\r\n            EhMKC1NjZW5hcmlvSWRzGAUgAygFEhQKDFBhc3NlbmdlcklkcxgGIAMoBRIR\r\n            CgltZW1vcnlJZHMYByADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCampDiaryMemory), ConfigDataCampDiaryMemory.Parser, new string[6] { "ID", "MainRoleIds", "HeroIds", "ScenarioIds", "PassengerIds", "memoryIds" }, null, null, null)
		}));
	}
}
