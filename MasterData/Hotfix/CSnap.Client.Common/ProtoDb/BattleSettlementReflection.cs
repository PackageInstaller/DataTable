using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public static class BattleSettlementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleSettlementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpkYi9iYXR0bGVfc2V0dGxlbWVudC5wcm90bxIIcHJvdG9fZGIaE29iamVj" + "dC9iYXR0bGUucHJvdG8iRAoPVXNlclNldHRsZW1lbnRzEjEKC3NldHRsZW1l" + "bnRzGAEgAygLMhwucHJvdG9fb2JqZWN0LlJvb21TZXR0bGVtZW50QhNaEXB4" + "L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.BattleReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserSettlements), UserSettlements.Parser, new string[1] { "Settlements" }, null, null, null)
		}));
	}
}
