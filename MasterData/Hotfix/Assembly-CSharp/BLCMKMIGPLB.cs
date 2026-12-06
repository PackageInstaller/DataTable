using System;

[Flags]
public enum BLCMKMIGPLB
{
	None = 0,
	PosX = 1,
	NegX = 2,
	PosZ = 4,
	NegZ = 8,
	All = PosX | NegX | PosZ | NegZ
}
