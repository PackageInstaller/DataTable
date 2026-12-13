using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GiftCDKeyExchangeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GiftCDKeyExchangeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdHaWZ0Q0RLZXlFeGNoYW5nZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RV\r\n            LlByb3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8iKQoUR2lmdENES2V5RXhj\r\n            aGFuZ2VSZXESEQoJR2lmdENEa2V5GAEgASgJIjwKFEdpZnRDREtleUV4Y2hh\r\n            bmdlQWNrEg4KBlJlc3VsdBgBIAEoBRIUCgxSZXN1bHREZXRhaWwYAiABKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(GiftCDKeyExchangeReq), GiftCDKeyExchangeReq.Parser, new string[1] { "GiftCDkey" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GiftCDKeyExchangeAck), GiftCDKeyExchangeAck.Parser, new string[2] { "Result", "ResultDetail" }, null, null, null)
		}));
	}
}
