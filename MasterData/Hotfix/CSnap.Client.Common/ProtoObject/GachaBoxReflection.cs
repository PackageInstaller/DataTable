using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class GachaBoxReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GachaBoxReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZvYmplY3QvZ2FjaGFfYm94LnByb3RvEgxwcm90b19vYmplY3QiRAoIR2Fj" + "aGFCb3gSCgoCaWQYASABKAUSGQoRZHJhd1Bvb2xJbmRleExpc3QYAiADKAUS" + "EQoJZHJhd0NvdW50GAMgASgFQhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIG" + "cHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(GachaBox), GachaBox.Parser, new string[3] { "Id", "DrawPoolIndexList", "DrawCount" }, null, null, null)
		}));
	}
}
