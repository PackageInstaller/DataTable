using Azur.HybridCLR;

public class CsHotfix
{
	public static void ApplyHotfix2()
	{
		HybridCLRHotfixLoader.ApplyHotfixFromResolvedPackage();
	}
}
