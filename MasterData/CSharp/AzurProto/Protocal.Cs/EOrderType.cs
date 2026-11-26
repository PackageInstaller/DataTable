using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EOrderType
{
	[ProtoEnum(Name = "EOT_None")]
	EOTNone,
	[ProtoEnum(Name = "EOT_Plot")]
	EOTPlot,
	[ProtoEnum(Name = "EOT_Fixed")]
	EOTFixed,
	[ProtoEnum(Name = "EOT_Middle")]
	EOTMiddle,
	[ProtoEnum(Name = "EOT_Hight")]
	EOTHight
}
