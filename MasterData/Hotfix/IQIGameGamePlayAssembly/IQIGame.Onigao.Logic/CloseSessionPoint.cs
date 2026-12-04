using System;

namespace IQIGame.Onigao.Logic;

[Flags]
public enum CloseSessionPoint
{
	None = 0,
	All = 0xFF,
	LeaveLevel = 1,
	LeaveBattle = 2
}
