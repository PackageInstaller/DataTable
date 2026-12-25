using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeFormationSetInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeFormationSetInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlRm9ybWF0aW9uU2V0SW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iywEKKUNvbmZpZ0RhdGFBYnlz\r\n            c2xDaGFsbGVuZ2VGb3JtYXRpb25TZXRJbmZvEgoKAklEGAIgASgFEjcKDkZp\r\n            cnN0SGFsZlNpZ25zGAMgAygOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0\r\n            b3JTaWduEh4KFlNlY29uZEhhbGZGb3JtYXRpb25NYXgYBCABKAUSOQoNU2Vj\r\n            b25kSGFsZlBvcxgFIAMoCzIiLkJsYWNrSmFjay5Db25maWdEYXRhLlNIYWxm\r\n            UG9zSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeFormationSetInfo), ConfigDataAbysslChallengeFormationSetInfo.Parser, new string[4] { "ID", "FirstHalfSigns", "SecondHalfFormationMax", "SecondHalfPos" }, null, null, null)
		}));
	}
}
