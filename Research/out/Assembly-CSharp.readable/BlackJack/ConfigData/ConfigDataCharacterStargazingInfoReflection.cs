using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterStargazingInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterStargazingInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhQ2hhcmFjdGVyU3RhcmdhemluZ0luZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvItsBCiFDb25maWdEYXRhQ2hhcmFjdGVyU3Rh\r\n            cmdhemluZ0luZm8SCgoCSUQYAiABKAUSDwoHU3RlcEtleRgDIAMoBRITCgtT\r\n            dGFyU3RlcEtleRgEIAMoBRIaChJTdGFyU3RlcFRlbXBsYXRlSWQYBSABKAUS\r\n            HAoUU3RhclN0ZXBUZW1wbGF0ZUZ1bmMYBiABKAUSSgoTUmVwbGFjZVN0YXJT\r\n            dGVwUnVsZRgHIAMoCzItLkJsYWNrSmFjay5Db25maWdEYXRhLlJlcGxhY2VT\r\n            dGFyU3RlcFJ1bGVJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterStargazingInfo), ConfigDataCharacterStargazingInfo.Parser, new string[6] { "ID", "StepKey", "StarStepKey", "StarStepTemplateId", "StarStepTemplateFunc", "ReplaceStarStepRule" }, null, null, null)
		}));
	}
}
