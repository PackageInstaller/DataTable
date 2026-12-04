using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class ServerInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ServerInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhvYmplY3Qvc2VydmVyX2luZm8ucHJvdG8SDHByb3RvX29iamVjdCJwCgpT" + "ZXJ2ZXJJbmZvEhEKCW9wZW5TdGFtcBgBIAEoAxIWCg50aW1lem9uZU9mZnNl" + "dBgCIAEoBRIRCgl0aW1lc3RhbXAYAyABKAMSEAoIc2VydmVySWQYBCABKAUS" + "EgoKc2VydmVyTmFtZRgFIAEoCSJcCg5TZXJ2ZXJCYXNlRGF0YRIQCghzZXJ2" + "ZXJJZBgBIAEoBRISCgpzZXJ2ZXJOYW1lGAIgASgJEhAKCG9wZW5UaW1lGAMg" + "ASgDEhIKCnNlcnZlclpvbmUYBCABKAlCF1oVcHgvcHJvdG8vcHJvdG9fb2Jq" + "ZWN0YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ServerInfo), ServerInfo.Parser, new string[5] { "OpenStamp", "TimezoneOffset", "Timestamp", "ServerId", "ServerName" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ServerBaseData), ServerBaseData.Parser, new string[4] { "ServerId", "ServerName", "OpenTime", "ServerZone" }, null, null, null)
		}));
	}
}
