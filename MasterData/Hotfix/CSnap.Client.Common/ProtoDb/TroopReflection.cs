using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class TroopReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TroopReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg5kYi90cm9vcC5wcm90bxIIcHJvdG9fZGIiQwoKVXNlclRyb29wcxIjCgZ0" + "cm9vcHMYASADKAsyEy5wcm90b19kYi5Vc2VyVHJvb3ASEAoIb3V0SW5kZXgY" + "AiABKAUiLAoJVXNlclRyb29wEhEKCXJvbGVDZmdJZBgBIAMoBRIMCgRuYW1l" + "GAIgASgJQhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserTroops), UserTroops.Parser, new string[2] { "Troops", "OutIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserTroop), UserTroop.Parser, new string[2] { "RoleCfgId", "Name" }, null, null, null)
		}));
	}
}
