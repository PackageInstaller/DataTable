using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class MiscReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MiscReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpNaXNjLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byK7AQoUQ29uZmlnRmlsZUNvbXBhcmVSZXESZwoT\r\n            U3JjRmlsZU5hbWUyTWQ1TGlzdBgBIAMoCzJKLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Db25maWdGaWxlQ29tcGFyZVJlcS5TcmNGaWxlTmFtZTJN\r\n            ZDVMaXN0RW50cnkaOgoYU3JjRmlsZU5hbWUyTWQ1TGlzdEVudHJ5EgsKA2tl\r\n            eRgBIAEoCRINCgV2YWx1ZRgCIAEoCToCOAEizQEKFENvbmZpZ0ZpbGVDb21w\r\n            YXJlQWNrEnMKGURpZmZlcmVudEZpbGVOYW1lMk1kNUxpc3QYASADKAsyUC5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuQ29uZmlnRmlsZUNvbXBhcmVB\r\n            Y2suRGlmZmVyZW50RmlsZU5hbWUyTWQ1TGlzdEVudHJ5GkAKHkRpZmZlcmVu\r\n            dEZpbGVOYW1lMk1kNUxpc3RFbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUY\r\n            AiABKAk6AjgBIicKDlZlcnNpb25TeW5jUmVxEhUKDUNsaWVudFZlcnNpb24Y\r\n            ASABKAkiJwoOVmVyc2lvblN5bmNBY2sSFQoNU2VydmVyVmVyc2lvbhgBIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(ConfigFileCompareReq), ConfigFileCompareReq.Parser, new string[1] { "SrcFileName2Md5List" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(ConfigFileCompareAck), ConfigFileCompareAck.Parser, new string[1] { "DifferentFileName2Md5List" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(VersionSyncReq), VersionSyncReq.Parser, new string[1] { "ClientVersion" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(VersionSyncAck), VersionSyncAck.Parser, new string[1] { "ServerVersion" }, null, null, null)
		}));
	}
}
