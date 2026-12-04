using System;

namespace Flux;

[Flags]
public enum CacheMode
{
	Editor = 1,
	RuntimeForward = 2,
	RuntimeBackwards = 4
}
