using System;

namespace Flux;

[Flags]
public enum FTrackCacheType
{
	None = 0,
	Editor = 1,
	Runtime = 2
}
