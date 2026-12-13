using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataChasmClientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataChasmClientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQ2hhc21DbGllbnRJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKSAQoZQ29uZmlnRGF0YUNoYXNtQ2xpZW50SW5mbxIKCgJJ\r\n            RBgCIAEoBRIVCg1Qcm9ncmVzc05vZGVzGAMgAygFEhgKEEluZm9ybWF0aW9u\r\n            Tm9kZXMYBCADKAUSEQoJQm9zc05vZGVzGAUgAygFEhAKCE1hcE5vZGVzGAYg\r\n            AygFEhMKC0RpYWxvZ05vZGVzGAcgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataChasmClientInfo), ConfigDataChasmClientInfo.Parser, new string[6] { "ID", "ProgressNodes", "InformationNodes", "BossNodes", "MapNodes", "DialogNodes" }, null, null, null)
		}));
	}
}
