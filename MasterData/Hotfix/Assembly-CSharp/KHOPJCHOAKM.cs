using System;

[Flags]
internal enum KHOPJCHOAKM
{
	None = 0,
	WorldObjects = 1,
	CustomMarkers = 2,
	MapEvents = 4,
	All = WorldObjects | CustomMarkers | MapEvents
}
