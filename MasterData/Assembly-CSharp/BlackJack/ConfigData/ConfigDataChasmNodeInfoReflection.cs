using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataChasmNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataChasmNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ2hhc21Ob2RlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8izAIKF0NvbmZpZ0RhdGFDaGFzbU5vZGVJbmZvEgoKAklEGAIg\r\n            ASgFEjUKCE5vZGVUeXBlGAMgASgOMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Q2hhc21Ob2RlVHlwZRIRCglOb2RlUGFyYW0YBCADKAUSTwoRQ2hhc21Ob2Rl\r\n            T3BlbkNvbmQYBSADKAsyNC5CbGFja0phY2suQ29uZmlnRGF0YS5DaGFzbU5v\r\n            ZGVJbmZvQ2hhc21Ob2RlT3BlbkNvbmQSEgoKRWZmZWN0TGlzdBgGIAMoBRIO\r\n            CgZEcm9wSWQYByABKAUSFAoMUHJvZ3Jlc3NJY29uGAggASgJEhAKCEJvc3NJ\r\n            Y29uGAkgASgJEhIKCk5hbWVTdHJLZXkYCiABKAkSEgoKRGVzY1N0cktleRgL\r\n            IAEoCRIWCg5Cb3NzTmFtZVN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataChasmNodeInfo), ConfigDataChasmNodeInfo.Parser, new string[11]
			{
				"ID", "NodeType", "NodeParam", "ChasmNodeOpenCond", "EffectList", "DropId", "ProgressIcon", "BossIcon", "NameStrKey", "DescStrKey",
				"BossNameStrKey"
			}, null, null, null)
		}));
	}
}
