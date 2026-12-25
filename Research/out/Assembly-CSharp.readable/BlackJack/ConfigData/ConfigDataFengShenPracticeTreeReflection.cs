using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenPracticeTreeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenPracticeTreeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRmVuZ1NoZW5QcmFjdGljZVRyZWUucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIq4ECh5Db25maWdEYXRhRmVuZ1NoZW5QcmFjdGlj\r\n            ZVRyZWUSCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgFEg8KB1JvdW5kSWQY\r\n            BCABKAUSQgoKTGluZTFOb2RlcxgFIAMoCzIuLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkZlbmdTaGVuUHJhY3RpY2VUcmVlTm9kZRJCCgpMaW5lMk5vZGVzGAYg\r\n            AygLMi4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmVuZ1NoZW5QcmFjdGljZVRy\r\n            ZWVOb2RlEkIKCkxpbmUzTm9kZXMYByADKAsyLi5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5GZW5nU2hlblByYWN0aWNlVHJlZU5vZGUSQgoKTGluZTROb2RlcxgI\r\n            IAMoCzIuLkJsYWNrSmFjay5Db25maWdEYXRhLkZlbmdTaGVuUHJhY3RpY2VU\r\n            cmVlTm9kZRJDCgtMaW5lMTJOb2RlcxgJIAMoCzIuLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkZlbmdTaGVuUHJhY3RpY2VUcmVlTm9kZRJDCgtMaW5lMzROb2Rl\r\n            cxgKIAMoCzIuLkJsYWNrSmFjay5Db25maWdEYXRhLkZlbmdTaGVuUHJhY3Rp\r\n            Y2VUcmVlTm9kZRJFCg1MaW5lMTIzNE5vZGVzGAsgAygLMi4uQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuRmVuZ1NoZW5QcmFjdGljZVRyZWVOb2RlYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenPracticeTree), ConfigDataFengShenPracticeTree.Parser, new string[10] { "ID", "CharId", "RoundId", "Line1Nodes", "Line2Nodes", "Line3Nodes", "Line4Nodes", "Line12Nodes", "Line34Nodes", "Line1234Nodes" }, null, null, null)
		}));
	}
}
