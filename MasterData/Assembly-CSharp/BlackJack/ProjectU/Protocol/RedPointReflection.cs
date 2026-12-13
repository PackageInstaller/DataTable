using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class RedPointReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RedPointReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg5SZWRQb2ludC5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            GhJDb21tb25EZWZpbmUucHJvdG8iZwoaUmVkUG9pbnRDaGFyU2V0dXBVcGRh\r\n            dGVSZXESSQoKVXBkYXRlSW5mbxgCIAEoCzI1LkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9SZWRQb2ludENoYXJTZXRVcEluZm8idwoaUmVkUG9p\r\n            bnRDaGFyU2V0dXBVcGRhdGVBY2sSDgoGUmVzdWx0GAEgASgFEkkKClVwZGF0\r\n            ZUluZm8YAiABKAsyNS5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            UmVkUG9pbnRDaGFyU2V0VXBJbmZvIrEDChhQcm9SZWRQb2ludENoYXJTZXRV\r\n            cEluZm8SHQoVQ2xvc2VBbGxDaGFyc1JlZFBvaW50GAIgASgIEm0KFFNwZWNp\r\n            YWxDaGFyc1JlZFBvaW50GAMgAygLMk8uQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb1JlZFBvaW50Q2hhclNldFVwSW5mby5TcGVjaWFsQ2hhcnNS\r\n            ZWRQb2ludEVudHJ5El8KDUNoYXJTZXR1cEluZm8YBCADKAsySC5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvUmVkUG9pbnRDaGFyU2V0VXBJbmZv\r\n            LkNoYXJTZXR1cEluZm9FbnRyeRo7ChlTcGVjaWFsQ2hhcnNSZWRQb2ludEVu\r\n            dHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoCDoCOAEaaQoSQ2hhclNl\r\n            dHVwSW5mb0VudHJ5EgsKA2tleRgBIAEoBRJCCgV2YWx1ZRgCIAEoCzIzLkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9JbnQyQm9vbEludGVybmFs\r\n            TWFwOgI4ASJ/ChVQcm9SZWRQb2ludFN5c3RlbUluZm8STQoOQ2hhcnNTZXRV\r\n            cEluZm8YASABKAsyNS5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            UmVkUG9pbnRDaGFyU2V0VXBJbmZvEhcKD0NoYXJTZXR1cEluaXRlZBgCIAEo\r\n            CGIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(RedPointCharSetupUpdateReq), RedPointCharSetupUpdateReq.Parser, new string[1] { "UpdateInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RedPointCharSetupUpdateAck), RedPointCharSetupUpdateAck.Parser, new string[2] { "Result", "UpdateInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProRedPointCharSetUpInfo), ProRedPointCharSetUpInfo.Parser, new string[3] { "CloseAllCharsRedPoint", "SpecialCharsRedPoint", "CharSetupInfo" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(ProRedPointSystemInfo), ProRedPointSystemInfo.Parser, new string[2] { "CharsSetUpInfo", "CharSetupInited" }, null, null, null)
		}));
	}
}
