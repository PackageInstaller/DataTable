using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiNodeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiNodeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhVGFpV3VYaVNodWFpTm9kZUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvItoBCh5Db25maWdEYXRhVGFpV3VYaVNodWFpTm9k\n            ZUluZm8SCgoCSUQYAiABKAUSPAoITm9kZVR5cGUYAyABKA4yKi5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5UYWlXdVhpU2h1YWlOb2RlVHlwZRJAChNVbmxvY2tD\n            b25kaXRpb25MaXN0GAQgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29u\n            ZGl0aW9uSW5mbxINCgVHcmlkWBgFIAEoBRINCgVHcmlkWRgGIAEoBRIOCgZp\n            c09uY2UYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiNodeInfo), ConfigDataTaiWuXiShuaiNodeInfo.Parser, new string[6] { "ID", "NodeType", "UnlockConditionList", "GridX", "GridY", "isOnce" }, null, null, null)
		}));
	}
}
