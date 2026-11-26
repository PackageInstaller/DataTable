namespace Azur.Gameplay.UI;

public sealed class PlayableJigsawPuzzleUIOptions : UIOptions
{
	public int playableIdOverride;

	public string dataString;

	public override void OnReset()
	{
		base.OnReset();
		dataString = string.Empty;
		playableIdOverride = 0;
	}
}
