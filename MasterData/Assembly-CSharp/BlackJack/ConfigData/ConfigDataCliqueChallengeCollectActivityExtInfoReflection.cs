using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeCollectActivityExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeCollectActivityExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjVDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlQ29sbGVjdEFjdGl2aXR5RXh0\r\n            SW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVE\r\n            ZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iswEKL0NvbmZpZ0Rh\r\n            dGFDbGlxdWVDaGFsbGVuZ2VDb2xsZWN0QWN0aXZpdHlFeHRJbmZvEgoKAklE\r\n            GAIgASgFEkUKDENoYWxsZW5nZUlkcxgDIAMoDjIvLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNsaXF1ZUNoYWxsZW5nZUNsaXF1ZVR5cGUSFQoNSW5jQ29sbGVj\r\n            dE51bRgEIAEoBRIWCg5TaG93Q29sbGVjdE51bRgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeCollectActivityExtInfo), ConfigDataCliqueChallengeCollectActivityExtInfo.Parser, new string[4] { "ID", "ChallengeIds", "IncCollectNum", "ShowCollectNum" }, null, null, null)
		}));
	}
}
