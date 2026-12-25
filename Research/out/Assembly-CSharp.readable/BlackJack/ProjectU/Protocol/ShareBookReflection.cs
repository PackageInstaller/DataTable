using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class ShareBookReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ShareBookReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9TaGFyZUJvb2sucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvIiIKFFBpY3R1cmVBbGJ1bVNoYXJlUmVx\r\n            EgoKAklEGAEgASgFIjIKFFBpY3R1cmVBbGJ1bVNoYXJlQWNrEg4KBlJlc3Vs\r\n            dBgBIAEoBRIKCgJJRBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(PictureAlbumShareReq), PictureAlbumShareReq.Parser, new string[1] { "ID" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(PictureAlbumShareAck), PictureAlbumShareAck.Parser, new string[2] { "Result", "ID" }, null, null, null)
		}));
	}
}
