using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class GachaBoxReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GachaBoxReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChdtZXNzYWdlL2dhY2hhX2JveC5wcm90bxILcHJvdG9fY3Ntc2caFm9iamVj" + "dC9nYWNoYV9ib3gucHJvdG8iQgoSU0NfR2FjaGFQb29sTm90aWZ5EiwKDHVz" + "ZXJHYWNoYUJveBgBIAMoCzIWLnByb3RvX29iamVjdC5HYWNoYUJveCIvCg9D" + "U19HYWNoYUJveERyYXcSCgoCaWQYASABKAUSEAoIaXNTaW5nbGUYAiABKAgi" + "xAEKD1NDX0dhY2hhQm94RHJhdxIRCgllcnJvckNvZGUYASABKAUSCgoCaWQY" + "AiABKAUSEwoLZHJhd1Jlc3VsdHMYAyADKAUSOgoHaXRlbU1hcBgEIAMoCzIp" + "LnByb3RvX2NzbXNnLlNDX0dhY2hhQm94RHJhdy5JdGVtTWFwRW50cnkSEQoJ" + "RHJhd0NvdW50GAUgASgFGi4KDEl0ZW1NYXBFbnRyeRILCgNrZXkYASABKAUS" + "DQoFdmFsdWUYAiABKAM6AjgBIjQKE0NTX0dhY2hhQm94RHJhd0l0ZW0SDgoG" + "aXRlbUlkGAIgASgFEg0KBWNvdW50GAMgASgFIt8BChNTQ19HYWNoYUJveERy" + "YXdJdGVtEhEKCWVycm9yQ29kZRgBIAEoBRIOCgZpdGVtSWQYAiABKAUSDQoF" + "Y291bnQYAyABKAUSEwoLZHJhd1Jlc3VsdHMYBCADKAUSPgoHaXRlbU1hcBgF" + "IAMoCzItLnByb3RvX2NzbXNnLlNDX0dhY2hhQm94RHJhd0l0ZW0uSXRlbU1h" + "cEVudHJ5EhEKCURyYXdDb3VudBgGIAEoBRouCgxJdGVtTWFwRW50cnkSCwoD" + "a2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4AUIWWhRweC9wcm90by9wcm90" + "b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.GachaBoxReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(SC_GachaPoolNotify), SC_GachaPoolNotify.Parser, new string[1] { "UserGachaBox" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GachaBoxDraw), CS_GachaBoxDraw.Parser, new string[2] { "Id", "IsSingle" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GachaBoxDraw), SC_GachaBoxDraw.Parser, new string[5] { "ErrorCode", "Id", "DrawResults", "ItemMap", "DrawCount" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GachaBoxDrawItem), CS_GachaBoxDrawItem.Parser, new string[2] { "ItemId", "Count" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GachaBoxDrawItem), SC_GachaBoxDrawItem.Parser, new string[6] { "ErrorCode", "ItemId", "Count", "DrawResults", "ItemMap", "DrawCount" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
