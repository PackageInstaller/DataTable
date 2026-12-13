using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSkillBatchChangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSkillBatchChangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU2tpbGxCYXRjaENoYW5nZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvInsKHkNvbmZpZ0RhdGFTa2lsbEJhdGNoQ2hhbmdl\r\n            SW5mbxIKCgJJRBgCIAEoBRJNChJDaGFuZ2VTa2lsbElkQVRvQnMYAyADKAsy\r\n            MS5CbGFja0phY2suQ29uZmlnRGF0YS5SZWxhdGlvbkZvclNraWxsQmF0Y2hD\r\n            aGFuZ2ViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSkillBatchChangeInfo), ConfigDataSkillBatchChangeInfo.Parser, new string[2] { "ID", "ChangeSkillIdAToBs" }, null, null, null)
		}));
	}
}
