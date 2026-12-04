using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class BattleInfinitePoiReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleInfinitePoiReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiBvYmplY3QvYmF0dGxlX2luZmluaXRlX3BvaS5wcm90bxIMcHJvdG9fb2Jq" + "ZWN0IjAKGFVzZXJJbmZpbml0ZVBvaU1hdGNoSW5mbxIUCgxwYXNzZWRDZmdJ" + "ZHMYASADKAUiNwoYSW5maW5pdGVQb2lNYWluVG93ZXJJbmZvEg0KBXNjb3Jl" + "GAEgASgFEgwKBHBhc3MYAiABKAhCF1oVcHgvcHJvdG8vcHJvdG9fb2JqZWN0" + "YgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserInfinitePoiMatchInfo), UserInfinitePoiMatchInfo.Parser, new string[1] { "PassedCfgIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(InfinitePoiMainTowerInfo), InfinitePoiMainTowerInfo.Parser, new string[2] { "Score", "Pass" }, null, null, null)
		}));
	}
}
