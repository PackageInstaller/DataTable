using System;

[Flags]
internal enum FMAAJJPGCIP
{
	None = 0,
	Geometry = 1,
	Shape = 2,
	Material = 4,
	Transition = 8,
	All = Geometry | Shape | Material | Transition
}
