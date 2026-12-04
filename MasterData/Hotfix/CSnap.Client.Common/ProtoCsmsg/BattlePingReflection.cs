using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class BattlePingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattlePingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChltZXNzYWdlL2JhdHRsZV9waW5nLnByb3RvEgtwcm90b19jc21zZxoYb2Jq" + "ZWN0L2JhdHRsZV9waW5nLnByb3RvIhYKFENTX0RzYVBpbmdTZXJ2ZXJMaXN0" + "IkoKFFNDX0RzYVBpbmdTZXJ2ZXJMaXN0EjIKDWRzYVNlcnZlckxpc3QYASAD" + "KAsyGy5wcm90b19vYmplY3QuRHNhU2VydmVyTGlzdEIWWhRweC9wcm90by9w" + "cm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.BattlePingReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(CS_DsaPingServerList), CS_DsaPingServerList.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_DsaPingServerList), SC_DsaPingServerList.Parser, new string[1] { "DsaServerList" }, null, null, null)
		}));
	}
}
