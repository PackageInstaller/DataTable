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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRHVuSHVhbmdVSUNvbXBsZW1lbnQucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqwBCh5Db25maWdEYXRhRHVuSHVhbmdVSUNvbXBs\r\n            ZW1lbnQSCgoCSUQYAiABKAUSEwoLSXNGdWxsSW1hZ2UYAyABKAgSEwoLRnVs\r\n            bEltYWdlSUQYBCABKAUSDwoHSW1hZ2VJRBgFIAEoBRIUCgxDaHBhdGVySW5k\r\n            ZXgYBiABKAUSEgoKTmFtZVN0cktleRgHIAEoCRIZChFDaGFwdGVyTmFtZVN0\r\n            cktleRgIIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDunHuangUIComplement), ConfigDataDunHuangUIComplement.Parser, new string[7] { "ID", "IsFullImage", "FullImageID", "ImageID", "ChpaterIndex", "NameStrKey", "ChapterNameStrKey" }, null, null, null)
		}));
	}
}
