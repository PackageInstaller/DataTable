using System;

[Flags]
public enum DKDBOKEGBKB
{
	None = 0,
	God = 1,
	TPS = 2,
	Any = 4,
	All = God | TPS | Any
}
