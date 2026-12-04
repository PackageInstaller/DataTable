using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class UserOrderReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserOrderReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdvYmplY3QvdXNlcl9vcmRlci5wcm90bxIMcHJvdG9fb2JqZWN0IroBCgxV" + "c2VyU2RrT3JkZXISDwoHdXNlcl9pZBgBIAEoDRIPCgdhY2NvdW50GAIgASgJ" + "EhIKCnByb2R1Y3RfaWQYAyABKAkSDgoGYW1vdW50GAQgASgFEhAKCG9yZGVy" + "X2lkGAUgASgJEgwKBHRpbWUYBiABKAMSDAoEY29kZRgHIAEoBRITCgtyZWNo" + "YXJnZV9pZBgIIAEoBRIPCgdwYXlfd2F5GAkgASgJEhAKCGN1cnJlbmN5GAog" + "ASgJIkYKDVNlbmRPcmRlckdvb2QSEAoIb3JkZXJfaWQYASABKAkSDwoHYWNj" + "b3VudBgCIAEoCRISCgpwcm9kdWN0X2lkGAMgASgJIjEKDFJldE9yZGVyR29v" + "ZBIQCghvcmRlcl9pZBgBIAEoCRIPCgdhY2NvdW50GAIgASgJQhdaFXB4L3By" + "b3RvL3Byb3RvX29iamVjdGIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(UserSdkOrder), UserSdkOrder.Parser, new string[10] { "UserId", "Account", "ProductId", "Amount", "OrderId", "Time", "Code", "RechargeId", "PayWay", "Currency" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SendOrderGood), SendOrderGood.Parser, new string[3] { "OrderId", "Account", "ProductId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RetOrderGood), RetOrderGood.Parser, new string[2] { "OrderId", "Account" }, null, null, null)
		}));
	}
}
