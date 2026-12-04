using System;

namespace CSnap.Client;

[Flags]
public enum eMapControllerId
{
	None = 0,
	Minimap = 1,
	Bigmap = 2,
	All = Minimap | Bigmap
}
