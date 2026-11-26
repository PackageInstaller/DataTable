using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public sealed class PlayablePipeConnectionUIOptions : UIOptions
{
	public string blockPrefabPath;

	public int playableIdOverride;

	public IReadOnlyDictionary<string, int> intParam;

	public override void OnReset()
	{
		base.OnReset();
		blockPrefabPath = null;
		playableIdOverride = 0;
	}
}
