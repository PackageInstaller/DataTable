using System;

[Flags]
public enum EGBIDPMOOIH : byte
{
	Unspecified = 0,
	Read = 1,
	Write = 2,
	ReadWrite = Read | Write
}
