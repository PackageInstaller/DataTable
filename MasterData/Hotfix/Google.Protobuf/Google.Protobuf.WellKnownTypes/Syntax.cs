using System;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public enum Syntax : Enum
{
	[OriginalName("SYNTAX_PROTO2")]
	Proto2,
	[OriginalName("SYNTAX_PROTO3")]
	Proto3
}
