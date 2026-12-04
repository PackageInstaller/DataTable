using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class MediaSubscribeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MediaSubscribeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhkYi9tZWRpYV9zdWJzY3JpYmUucHJvdG8SCHByb3RvX2RiIo8BChVVc2Vy" + "TWVkaWFTdWJzY3JpYmVNYXASQwoKbWVkaWFJZE1hcBgBIAMoCzIvLnByb3Rv" + "X2RiLlVzZXJNZWRpYVN1YnNjcmliZU1hcC5NZWRpYUlkTWFwRW50cnkaMQoP" + "TWVkaWFJZE1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToC" + "OAFCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserMediaSubscribeMap), UserMediaSubscribeMap.Parser, new string[1] { "MediaIdMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
