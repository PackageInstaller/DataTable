using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class MediaSubscribeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MediaSubscribeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChxvYmplY3QvbWVkaWFfc3Vic2NyaWJlLnByb3RvEgxwcm90b19vYmplY3Qq" + "SAoVTUVESUFfU1VCU0NSSUJFX1NUQVRFEgwKCE1TU19Ob25lEAASEAoMTVNT" + "X0NvbXBsZXRlEAESDwoLTVNTX1JlY2VpdmUQAkIXWhVweC9wcm90by9wcm90" + "b19vYmplY3RiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(MEDIA_SUBSCRIBE_STATE) }, null));
	}
}
