using System;

[Flags]
public enum MBAAFEHFPMH : byte
{
	None = 0,
	Enter = 1,
	Exit = 2,
	Both = Enter | Exit
}
