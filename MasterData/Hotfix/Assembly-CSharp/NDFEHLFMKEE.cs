using System;

[Flags]
public enum NDFEHLFMKEE
{
	None = 0,
	ShowInTPS = 1,
	ShowInInvisible = 2,
	All = ShowInTPS | ShowInInvisible
}
