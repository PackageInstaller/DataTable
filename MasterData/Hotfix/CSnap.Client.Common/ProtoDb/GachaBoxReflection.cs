using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class GachaBoxReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GachaBoxReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJkYi9nYWNoYV9ib3gucHJvdG8SCHByb3RvX2RiGhZvYmplY3QvZ2FjaGFf" + "Ym94LnByb3RvIjwKDFVzZXJHYWNoYUJveBIsCgx1c2VyR2FjaGFCb3gYASAD" + "KAsyFi5wcm90b19vYmplY3QuR2FjaGFCb3hCE1oRcHgvcHJvdG8vcHJvdG9f" + "ZGJiBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.GachaBoxReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserGachaBox), UserGachaBox.Parser, new string[1] { "UserGachaBox_" }, null, null, null)
		}));
	}
}
