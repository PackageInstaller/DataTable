using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueCharacterReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueCharacterReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQ2xpcXVlQ2hhcmFjdGVyLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKhAQoZQ29uZmlnRGF0YUNsaXF1ZUNoYXJhY3RlchIKCgJJ\r\n            RBgCIAEoBRI8Cg9VbkxvY2tDb25kaXRpb24YAyADKAsyIy5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5Db25kaXRpb25JbmZvEjoKDURlYWRDb25kaXRpb24YBCAD\r\n            KAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueCharacter), ConfigDataCliqueCharacter.Parser, new string[3] { "ID", "UnLockCondition", "DeadCondition" }, null, null, null)
		}));
	}
}
