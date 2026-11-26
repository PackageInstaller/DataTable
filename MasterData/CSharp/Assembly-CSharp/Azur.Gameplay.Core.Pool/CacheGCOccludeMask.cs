namespace Azur.Gameplay.Core.Pool;

public enum CacheGCOccludeMask
{
	None = 0,
	Standalone = 1,
	Mobile = 2,
	Editor = 4,
	OtherPlatform = 0x100,
	HighMemory = 0x400
}
