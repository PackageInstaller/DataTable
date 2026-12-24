internal static class $BurstDirectCallInitializer
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	private static void Initialize()
	{
		AllocatorManager.Initialize$StackAllocator_Try_000000A2$BurstDirectCall();
		AllocatorManager.Initialize$SlabAllocator_Try_000000B0$BurstDirectCall();
		RewindableAllocator.Try_000008B3$BurstDirectCall.Initialize();
		xxHash3.Hash64Long_000008F4$BurstDirectCall.Initialize();
		xxHash3.Hash128Long_000008FB$BurstDirectCall.Initialize();
	}
}
