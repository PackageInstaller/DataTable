namespace CSnap.Gameplay;

public struct SpawnParams(string assetPath, bool async = false, bool outScreen = false)
{
	public string assetPath = assetPath;

	public bool async = async;

	public bool outScreen = outScreen;
}
