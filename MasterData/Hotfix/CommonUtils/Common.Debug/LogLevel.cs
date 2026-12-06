using System;

namespace Common.Debug;

[Flags]
public enum LogLevel
{
	None = 0,
	Debug = 1,
	Info = 2,
	Warn = 4,
	Error = 8
}
