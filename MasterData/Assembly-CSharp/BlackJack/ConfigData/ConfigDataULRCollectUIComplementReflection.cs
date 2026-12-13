using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataULRCollectUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataULRCollectUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhVUxSQ29sbGVjdFVJQ29tcGxlbWVudC5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8igwEKIENvbmZpZ0RhdGFVTFJDb2xsZWN0VUlD\n            b21wbGVtZW50EgoKAklEGAIgASgFEhEKCUJvb2tJbWFnZRgDIAEoCRIgChhD\n            aGFyYWN0ZXJTdG9yeU5hbWVTdHJLZXkYBCABKAkSHgoWQ29tcENoYXB0ZXJU\n            aXRsZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataULRCollectUIComplement), ConfigDataULRCollectUIComplement.Parser, new string[4] { "ID", "BookImage", "CharacterStoryNameStrKey", "CompChapterTitleStrKey" }, null, null, null)
		}));
	}
}
