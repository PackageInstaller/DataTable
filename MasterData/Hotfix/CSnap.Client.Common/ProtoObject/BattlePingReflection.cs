using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattlePingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattlePingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhvYmplY3QvYmF0dGxlX3BpbmcucHJvdG8SDHByb3RvX29iamVjdCJMCg1E" + "c2FTZXJ2ZXJMaXN0EhEKCWRzYUFyZWFJZBgBIAEoBRIoCgNkc2EYAiADKAsy" + "Gy5wcm90b19vYmplY3QuRHNhU2VydmVySW5mbyIbCg1Ec2FTZXJ2ZXJJbmZv" + "EgoKAmlwGAEgASgJQhdaFXB4L3Byb3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(DsaServerList), DsaServerList.Parser, new string[2] { "DsaAreaId", "Dsa" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(DsaServerInfo), DsaServerInfo.Parser, new string[1] { "Ip" }, null, null, null)
		}));
	}
}
