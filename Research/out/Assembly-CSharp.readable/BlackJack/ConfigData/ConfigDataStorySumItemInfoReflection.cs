using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStorySumItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStorySumItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU3RvcnlTdW1JdGVtSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8i0QQKGkNvbmZpZ0RhdGFTdG9yeVN1bUl0ZW1JbmZvEgoK\r\n            AklEGAIgASgFEjsKC0dhbWVGdW5UeXBlGAMgASgOMiYuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuR2FtZUZ1bmN0aW9uVHlwZRI8Cg9KdW1wR2FtZUZ1blR5cGUY\r\n            BCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5TdG9yeUp1bXBJbmZvEjoK\r\n            DU9wZW5Db25kaXRpb24YBSADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5D\r\n            b25kaXRpb25JbmZvEjMKCEZ1blBhcmFtGAYgAygLMiEuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuU1NJdGVtUGFyYW0SGQoRRXhjbHVkZVByb2Nlc3NJZHMYByAD\r\n            KAUSFgoORXhjbHVkZURyb3BJZHMYCCADKAUSDwoHSXRlbUlkcxgJIAMoBRIP\r\n            CgdCR0ltYWdlGAogASgJEhcKD1N1YlNtYWxsQkdJbWFnZRgLIAEoCRIMCgRJ\r\n            Y29uGAwgASgJEhQKDFN1YkJvcmRlclRhZxgNIAEoCRI0CglBZGp1c3RQb3MY\r\n            DiADKAsyIS5CbGFja0phY2suQ29uZmlnRGF0YS5PZmZzZXRTY2FsZRITCgtU\r\n            aXRsZVN0cktleRgPIAEoCRIWCg5UaXRsZVRhZ1N0cktleRgQIAEoCRIWCg5T\r\n            dWJUaXRsZVN0cktleRgRIAEoCRISCgpEZXNjU3RyS2V5GBIgASgJEhoKElN1\r\n            YkJvdHRvbVRhZ1N0cktleRgTIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStorySumItemInfo), ConfigDataStorySumItemInfo.Parser, new string[18]
			{
				"ID", "GameFunType", "JumpGameFunType", "OpenCondition", "FunParam", "ExcludeProcessIds", "ExcludeDropIds", "ItemIds", "BGImage", "SubSmallBGImage",
				"Icon", "SubBorderTag", "AdjustPos", "TitleStrKey", "TitleTagStrKey", "SubTitleStrKey", "DescStrKey", "SubBottomTagStrKey"
			}, null, null, null)
		}));
	}
}
