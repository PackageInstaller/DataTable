using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardCustomBufReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardCustomBufReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU291U2hlbkNhcmRDdXN0b21CdWYucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIrABCh5Db25maWdEYXRhU291U2hlbkNhcmRDdXN0\r\n            b21CdWYSCgoCSUQYAiABKAUSPwoHQnVmVHlwZRgDIAEoDjIuLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlNvdVNoZW5DYXJkQ3VzdG9tQnVmVHlwZRISCgpGdW5j\r\n            UGFyYW1zGAQgAygFEhIKCk5hbWVTdHJLZXkYBSABKAkSGQoRRGVzY3JpcHRp\r\n            b25TdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardCustomBuf), ConfigDataSouShenCardCustomBuf.Parser, new string[5] { "ID", "BufType", "FuncParams", "NameStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
