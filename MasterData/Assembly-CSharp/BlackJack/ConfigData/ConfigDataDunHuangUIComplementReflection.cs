using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDunHuangUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDunHuangUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhRHVuSHVhbmdVSUNvbXBsZW1lbnQucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIqwBCh5Db25maWdEYXRhRHVuSHVhbmdVSUNvbXBs\n            ZW1lbnQSCgoCSUQYAiABKAUSEwoLSXNGdWxsSW1hZ2UYAyABKAgSEwoLRnVs\n            bEltYWdlSUQYBCABKAUSDwoHSW1hZ2VJRBgFIAEoBRIUCgxDaHBhdGVySW5k\n            ZXgYBiABKAUSEgoKTmFtZVN0cktleRgHIAEoCRIZChFDaGFwdGVyTmFtZVN0\n            cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangUIComplement), ConfigDataDunHuangUIComplement.Parser, new string[7] { "ID", "IsFullImage", "FullImageID", "ImageID", "ChpaterIndex", "NameStrKey", "ChapterNameStrKey" }, null, null, null)
		}));
	}
}
