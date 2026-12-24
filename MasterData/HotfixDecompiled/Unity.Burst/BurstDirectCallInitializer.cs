internal static class $BurstDirectCallInitializer
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	private static void Initialize()
	{
		BurstCompiler.Initialize$BurstCompilerHelper_IsBurstEnabled_00000145$BurstDirectCall();
		X86.DoSetCSRTrampoline_00000129$BurstDirectCall.Initialize();
		X86.DoGetCSRTrampoline_0000012A$BurstDirectCall.Initialize();
	}
}
