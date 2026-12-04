using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class MessageIdReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MessageIdReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNkYi9tZXNzYWdlX2lkLnByb3RvEghwcm90b19kYipGCgZNU0dfSUQSDAoI" + "TVNHX05PTkUQABIWChFNU0dfTERfREJPcGVyYXRvchD0AxIWChFNU0dfRExf" + "REJPcGVyYXRvchD1A0ITWhFweC9wcm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(MSG_ID) }, null));
	}
}
