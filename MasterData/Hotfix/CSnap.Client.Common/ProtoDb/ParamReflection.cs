using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class ParamReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ParamReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg5kYi9wYXJhbS5wcm90bxIIcHJvdG9fZGIiMQoJVXNlclBhcmFtEiQKC3Vz" + "ZXJfcGFyYW1zGAIgAygLMg8ucHJvdG9fZGIuUGFyYW0ilgEKBVBhcmFtEhAK" + "CHBhcmFtX2lkGAEgASgFEg0KBXZhbHVlGAIgASgDEi0KB2NvbXBvc2UYAyAD" + "KAsyHC5wcm90b19kYi5QYXJhbS5Db21wb3NlRW50cnkSDQoFYm9udXMYBCAB" + "KAMaLgoMQ29tcG9zZUVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEo" + "AzoCOAFCE1oRcHgvcHJvdG8vcHJvdG9fZGJiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserParam), UserParam.Parser, new string[1] { "UserParams" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(Param), Param.Parser, new string[4] { "ParamId", "Value", "Compose", "Bonus" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
