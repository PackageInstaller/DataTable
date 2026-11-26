namespace Lens.Gameplay.Tools.BugDiag;

public static class BugDiag
{
	private const int MaxDetailLength = 256;

	private const int MaxStackFrames = 8;

	public static bool Enabled => false;

	public static void Mark(string bugId, string key, string detail = null)
	{
	}

	public static void MarkKV(string bugId, string key, params object[] kv)
	{
	}

	public static void MarkStack(string bugId, string key, string detail = null)
	{
	}

	public static void Clear()
	{
	}
}
