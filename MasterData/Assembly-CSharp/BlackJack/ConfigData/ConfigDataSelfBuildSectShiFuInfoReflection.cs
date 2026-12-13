using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectShiFuInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectShiFuInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhU2VsZkJ1aWxkU2VjdFNoaUZ1SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ifAogQ29uZmlnRGF0YVNlbGZCdWlsZFNlY3RT\r\n            aGlGdUluZm8SCgoCSUQYAiABKAUSOAoJU2hpRnVUeXBlGAMgASgOMiUuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuU0JTZWN0U2hpVHVUeXBlEhIKCkRlc2NTdHJL\r\n            ZXkYBCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectShiFuInfo), ConfigDataSelfBuildSectShiFuInfo.Parser, new string[3] { "ID", "ShiFuType", "DescStrKey" }, null, null, null)
		}));
	}
}
