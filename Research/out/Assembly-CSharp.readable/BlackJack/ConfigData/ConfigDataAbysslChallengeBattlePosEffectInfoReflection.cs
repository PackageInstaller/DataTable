using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeBattlePosEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeBattlePosEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlQmF0dGxlUG9zRWZmZWN0SW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iigEKLENvbmZpZ0RhdGFB\r\n            Ynlzc2xDaGFsbGVuZ2VCYXR0bGVQb3NFZmZlY3RJbmZvEgoKAklEGAIgASgF\r\n            Eg4KBkJ1ZklkMRgDIAEoBRIOCgZCdWZJZDIYBCABKAUSFgoOQnVmMURlc2NT\r\n            dHJLZXkYBSABKAkSFgoOQnVmMkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeBattlePosEffectInfo), ConfigDataAbysslChallengeBattlePosEffectInfo.Parser, new string[5] { "ID", "BufId1", "BufId2", "Buf1DescStrKey", "Buf2DescStrKey" }, null, null, null)
		}));
	}
}
