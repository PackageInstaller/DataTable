using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMusicalEvaluateJudgeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMusicalEvaluateJudgeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhTXVzaWNhbEV2YWx1YXRlSnVkZ2UucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIn4KHkNvbmZpZ0RhdGFNdXNpY2FsRXZhbHVhdGVK\n            dWRnZRIKCgJJRBgCIAEoBRI/CgxFdmFsdWF0ZVR5cGUYAyABKA4yKS5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5NdXNpY2FsRXZhbHVhdGVUeXBlEg8KB1BlcmNl\n            bnQYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMusicalEvaluateJudge), ConfigDataMusicalEvaluateJudge.Parser, new string[3] { "ID", "EvaluateType", "Percent" }, null, null, null)
		}));
	}
}
