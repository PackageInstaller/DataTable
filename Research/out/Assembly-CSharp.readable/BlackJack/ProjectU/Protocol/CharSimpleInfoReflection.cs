using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CharSimpleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CharSimpleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChRDaGFyU2ltcGxlSW5mby5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8iNgoUR2V0Q2hhclNpbXBsZUlu\r\n            Zm9SZXESDgoGVXNlcklkGAEgASgJEg4KBkNoYXJJZBgCIAEoBSLfAQoUR2V0\r\n            Q2hhclNpbXBsZUluZm9BY2sSDgoGUmVzdWx0GAEgASgFEg4KBlVzZXJJZBgC\r\n            IAEoCRIOCgZDaGFySWQYAyABKAUSRgoOQ2hhclNpbXBsZUluZm8YBCABKAsy\r\n            Li5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQ2hhclNpbXBsZUlu\r\n            Zm8STwoZQ2hhcmFjdGVyU2hvd1N3aXRjaFN0YXRlcxgFIAMoCzIsLkJsYWNr\r\n            SmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9JbnQyQm9vbFBhaXJiBnByb3Rv\r\n            Mw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(GetCharSimpleInfoReq), GetCharSimpleInfoReq.Parser, new string[2] { "UserId", "CharId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetCharSimpleInfoAck), GetCharSimpleInfoAck.Parser, new string[5] { "Result", "UserId", "CharId", "CharSimpleInfo", "CharacterShowSwitchStates" }, null, null, null)
		}));
	}
}
