using System;

[Flags]
internal enum DIJKNNNLPCI : byte
{
	Default = 0,
	AllowNoHandler = 1,
	AllowMultiHandler = 2,
	AllowDuplicateHandler = 4
}
