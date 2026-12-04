using System;

namespace Model;

[Flags]
public enum eReportReason : uint
{
	None = 0u,
	UsePlugin = 1u,
	NickNameVio = 2u,
	NegativePlay = 4u,
	Other = 8u,
	ChatVio = 0x10u
}
