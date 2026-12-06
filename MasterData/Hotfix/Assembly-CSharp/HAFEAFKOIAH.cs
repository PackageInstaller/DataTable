using System;

[Flags]
public enum HAFEAFKOIAH
{
	None = 0,
	ALIVE = 1,
	DIE = 2,
	HIDE = 4,
	Win = 8,
	DisableControlTag = DIE | HIDE | Win,
	DisableControlTagWithoutWin = 6
}
